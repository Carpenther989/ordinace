// Ordinace Na Vyhlídce – Client Application
const API_BASE = '/api';

const state = {
  doctors: [],
  selectedDoctorId: null,
  currentWeekMonday: getMonday(new Date()),
  procedures: [],
  defaultDuration: parseInt(localStorage.getItem('defaultSlotDuration') || '15', 10),
  activeView: 'calendar-view',
  selectedAppointment: null,
  nearestFoundSlot: null
};

// --- Initialization ---
document.addEventListener('DOMContentLoaded', async () => {
  initTheme();
  initNavigation();
  initSettings();
  initModals();

  await loadDoctors();
  await loadProcedures();

  if (state.doctors.length > 0) {
    selectDoctor(state.doctors[0].id);
  }

  setupEventListeners();
});

// --- Theme Management ---
function initTheme() {
  const savedTheme = localStorage.getItem('appTheme') || 
    (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  
  applyTheme(savedTheme);

  const toggleBtn = document.getElementById('theme-toggle');
  if (toggleBtn) {
    toggleBtn.addEventListener('click', () => {
      const current = document.documentElement.getAttribute('data-theme');
      const next = current === 'dark' ? 'light' : 'dark';
      applyTheme(next);
    });
  }
}

function applyTheme(theme) {
  document.documentElement.setAttribute('data-theme', theme);
  localStorage.setItem('appTheme', theme);
  const toggleBtn = document.getElementById('theme-toggle');
  if (toggleBtn) {
    toggleBtn.textContent = theme === 'dark' ? '☀️' : '🌙';
  }
  const radio = document.querySelector(`input[name="theme-radio"][value="${theme}"]`);
  if (radio) radio.checked = true;
}

// --- Navigation ---
function initNavigation() {
  const navBtns = document.querySelectorAll('#main-nav .nav-btn');
  navBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      const targetView = btn.getAttribute('data-view');
      switchView(targetView);
    });
  });
}

function switchView(viewId) {
  state.activeView = viewId;

  document.querySelectorAll('#main-nav .nav-btn').forEach(b => {
    b.classList.toggle('active', b.getAttribute('data-view') === viewId);
  });

  document.querySelectorAll('.view-section').forEach(sec => {
    sec.classList.toggle('active', sec.id === viewId);
  });

  if (viewId === 'calendar-view') {
    renderCalendar();
  } else if (viewId === 'patients-view') {
    loadPatients();
  } else if (viewId === 'cancellations-view') {
    loadCancellationReport();
  } else if (viewId === 'reports-view') {
    populateReportDoctors();
  } else if (viewId === 'absence-view') {
    populateAbsenceDoctors();
  }
}

// --- Data Loaders ---
async function loadDoctors() {
  try {
    const res = await fetch(`${API_BASE}/doctors`);
    if (!res.ok) throw new Error('Nepodařilo se načíst seznam lékařů');
    state.doctors = await res.json();
    renderDoctorTabs();
  } catch (err) {
    console.error(err);
  }
}

async function loadProcedures() {
  try {
    const res = await fetch(`${API_BASE}/procedures`);
    if (!res.ok) throw new Error('Nepodařilo se načíst číselník výkonů');
    state.procedures = await res.json();
  } catch (err) {
    console.error(err);
  }
}

// --- Doctor Tabs ---
function renderDoctorTabs() {
  const container = document.getElementById('doctor-tabs');
  if (!container) return;
  container.innerHTML = '';

  state.doctors.forEach(doc => {
    const btn = document.createElement('button');
    btn.className = `doctor-tab-btn ${doc.id === state.selectedDoctorId ? 'active' : ''}`;
    btn.innerHTML = `
      <span class="indicator" style="background-color: ${doc.colorCode}"></span>
      <span>${doc.title} ${doc.firstName} ${doc.lastName}</span>
    `;
    btn.addEventListener('click', () => selectDoctor(doc.id));
    container.appendChild(btn);
  });
}

function selectDoctor(doctorId) {
  state.selectedDoctorId = doctorId;
  renderDoctorTabs();
  renderCalendar();
}

// --- Weekly Calendar ---
function getMonday(d) {
  const date = new Date(d);
  const day = date.getDay();
  const diff = date.getDate() - day + (day === 0 ? -6 : 1);
  date.setHours(0, 0, 0, 0);
  date.setDate(diff);
  return date;
}

function formatLocalDateISO(d) {
  const year = d.getFullYear();
  const month = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

async function renderCalendar() {
  if (!state.selectedDoctorId) return;

  const currentMonday = state.currentWeekMonday;
  const currentFriday = new Date(currentMonday);
  currentFriday.setDate(currentMonday.getDate() + 4);

  const labelEl = document.getElementById('current-week-label');
  if (labelEl) {
    labelEl.textContent = `${formatDateCzech(currentMonday)} – ${formatDateCzech(currentFriday)}`;
  }

  const gridEl = document.getElementById('calendar-grid');
  if (!gridEl) return;
  gridEl.innerHTML = '<div style="grid-column: 1 / -1; padding: 2rem; text-align: center; color: var(--text-muted);">Načítám rozvrh diáře...</div>';

  try {
    const mondayStr = formatLocalDateISO(currentMonday);
    const duration = state.defaultDuration;
    const res = await fetch(`${API_BASE}/calendar/slots?doctorId=${state.selectedDoctorId}&weekStartDate=${mondayStr}&slotDurationMinutes=${duration}`);
    if (!res.ok) throw new Error('Chyba při načítání slotů');

    const slots = await res.json();
    renderGridStructure(slots, currentMonday, duration);
  } catch (err) {
    gridEl.innerHTML = `<div style="grid-column: 1 / -1; padding: 2rem; text-align: center; color: var(--danger);">Chyba načítání: ${err.message}</div>`;
  }
}

function renderGridStructure(slots, mondayDate, duration) {
  const gridEl = document.getElementById('calendar-grid');
  gridEl.innerHTML = '';

  // 1. Headers: Corner + 5 working days
  const corner = document.createElement('div');
  corner.className = 'grid-header time-col';
  corner.textContent = 'Čas';
  gridEl.appendChild(corner);

  const dayNames = ['Pondělí', 'Úterý', 'Středa', 'Čtvrtek', 'Pátek'];
  for (let i = 0; i < 5; i++) {
    const d = new Date(mondayDate);
    d.setDate(mondayDate.getDate() + i);
    const header = document.createElement('div');
    header.className = 'grid-header';
    header.innerHTML = `<div>${dayNames[i]}</div><div style="font-size: 0.75rem; font-weight: normal; color: var(--text-muted);">${d.getDate()}. ${d.getMonth() + 1}.</div>`;
    gridEl.appendChild(header);
  }

  // 2. Timeslots between 07:00 and 18:00
  const startHour = 7;
  const endHour = 18;
  const totalSlotsPerDay = Math.floor(((endHour - startHour) * 60) / duration);
  const appointmentsMap = new Map();

  for (let slotIndex = 0; slotIndex < totalSlotsPerDay; slotIndex++) {
    const minutesFromDayStart = slotIndex * duration;
    const slotHour = startHour + Math.floor(minutesFromDayStart / 60);
    const slotMinute = minutesFromDayStart % 60;
    const timeLabel = `${String(slotHour).padStart(2, '0')}:${String(slotMinute).padStart(2, '0')}`;

    // Time Column
    const timeCol = document.createElement('div');
    timeCol.className = 'time-cell';
    timeCol.innerHTML = `<span>${timeLabel}</span>`;
    gridEl.appendChild(timeCol);

    // 5 Day Columns
    for (let dayIndex = 0; dayIndex < 5; dayIndex++) {
      const slotData = slots.find(s => {
        const sTime = parseClinicDate(s.startTime);
        const dayDiff = Math.floor((sTime - mondayDate) / (1000 * 60 * 60 * 24));
        return dayDiff === dayIndex && sTime.getHours() === slotHour && sTime.getMinutes() === slotMinute;
      });

      const cell = document.createElement('div');
      cell.className = 'slot-cell';

      if (!slotData) {
        cell.classList.add('slot-outside');
        cell.title = 'Mimo ordinační hodiny';
      } else {
        switch (slotData.state) {
          case 0: // Available
            cell.classList.add('slot-available');
            cell.title = `Volný termín (${timeLabel}) - klikněte pro objednání`;
            cell.addEventListener('click', () => openBookingModal(slotData.startTime));
            break;
          case 1: // Occupied (proportional cards rendered on top; remaining free 5-min gaps stay clickable)
            {
              const slotApps = (slotData.appointments && slotData.appointments.length > 0)
                ? slotData.appointments
                : (slotData.appointmentId ? [{
                    appointmentId: slotData.appointmentId,
                    startTime: slotData.appointmentStartTime || slotData.startTime,
                    endTime: slotData.appointmentEndTime || slotData.endTime,
                    patientName: slotData.patientName,
                    reasonForVisit: slotData.reasonForVisit
                  }] : []);

              for (const app of slotApps) {
                if (app.appointmentId && !appointmentsMap.has(app.appointmentId)) {
                  appointmentsMap.set(app.appointmentId, {
                    appointmentId: app.appointmentId,
                    dayIndex,
                    appointmentStartTime: app.startTime,
                    appointmentEndTime: app.endTime,
                    patientName: app.patientName,
                    reasonForVisit: app.reasonForVisit
                  });
                }
              }

              cell.classList.add('slot-available');

              // Find the first free 5-minute time point inside [slotStart, slotEnd)
              const slotStart = parseClinicDate(slotData.startTime);
              const slotEnd = parseClinicDate(slotData.endTime);
              let firstFreeTime = null;
              for (let t = new Date(slotStart); t < slotEnd; t = new Date(t.getTime() + 5 * 60000)) {
                const tEnd = new Date(t.getTime() + 5 * 60000);
                const isCovered = slotApps.some(a => {
                  const aStart = parseClinicDate(a.startTime);
                  const aEnd = parseClinicDate(a.endTime);
                  return t < aEnd && tEnd > aStart;
                });
                if (!isCovered) {
                  firstFreeTime = t;
                  break;
                }
              }

              if (firstFreeTime) {
                const freeStartStr = formatLocalDateTimeLocal(firstFreeTime);
                const freeLabel = `${String(firstFreeTime.getHours()).padStart(2, '0')}:${String(firstFreeTime.getMinutes()).padStart(2, '0')}`;
                cell.title = `Volný termín (${freeLabel}) - klikněte pro objednání`;
                cell.addEventListener('click', () => openBookingModal(freeStartStr));
              } else {
                cell.title = `Rezervace: ${slotData.patientName || 'Objednáno'} (${slotData.reasonForVisit || 'Kontrola'})`;
              }
            }
            break;
          case 2: // OutsideWorkingHours
            cell.classList.add('slot-outside');
            cell.title = 'Mimo ordinační hodiny lékaře';
            break;
          case 3: // DoctorAbsent
            cell.classList.add('slot-absent');
            cell.innerHTML = `<div style="color: var(--slot-absent-text); font-weight: 700;">⚠️ Nemoc / Absence</div>`;
            cell.title = slotData.reasonForVisit || 'Lékař omluven';
            break;
        }
      }

      gridEl.appendChild(cell);
    }
  }

  // 3. Render current time indicator if current week is displayed
  renderAppointmentCards(gridEl, appointmentsMap, startHour, endHour);
  renderTimelineIndicator(gridEl, mondayDate, startHour, endHour);
}

function renderAppointmentCards(gridEl, appointmentsMap, startHour, endHour) {
  if (appointmentsMap.size === 0) return;

  requestAnimationFrame(() => {
    gridEl.querySelectorAll('.appointment-card').forEach(el => el.remove());

    const header = gridEl.querySelector('.grid-header');
    const headerHeight = header ? header.offsetHeight : 40;
    const totalHeight = gridEl.offsetHeight - headerHeight;
    const colWidth = (gridEl.offsetWidth - 80) / 5;
    const totalMinutes = (endHour - startHour) * 60;

    for (const app of appointmentsMap.values()) {
      const appStart = parseClinicDate(app.appointmentStartTime);
      const appEnd = parseClinicDate(app.appointmentEndTime);

      const startMinutes = (appStart.getHours() - startHour) * 60 + appStart.getMinutes();
      const endMinutes = (appEnd.getHours() - startHour) * 60 + appEnd.getMinutes();

      const clampedStart = Math.max(0, startMinutes);
      const clampedEnd = Math.min(totalMinutes, endMinutes);
      if (clampedEnd <= clampedStart) continue;

      const topPx = headerHeight + (clampedStart / totalMinutes) * totalHeight;
      const heightPx = ((clampedEnd - clampedStart) / totalMinutes) * totalHeight;
      const leftPx = 80 + (app.dayIndex * colWidth) + 2;
      const widthPx = colWidth - 4;

      const card = document.createElement('div');
      card.className = 'appointment-card';
      if (heightPx < 30) {
        card.classList.add('compact');
      }
      card.style.top = `${topPx}px`;
      card.style.height = `${Math.max(heightPx - 2, 18)}px`;
      card.style.left = `${leftPx}px`;
      card.style.width = `${widthPx}px`;

      card.innerHTML = `
        <div class="patient-name">👤 ${app.patientName || 'Objednáno'}</div>
        <div class="slot-note">${app.reasonForVisit || 'Kontrola'}</div>
      `;
      card.title = `Rezervace: ${app.patientName || 'Objednáno'} (${app.reasonForVisit || 'Kontrola'})`;
      card.addEventListener('click', (e) => {
        e.stopPropagation();
        openAppointmentDetails(app.appointmentId);
      });

      gridEl.appendChild(card);
    }
  });
}

function renderTimelineIndicator(gridEl, mondayDate, startHour, endHour) {
  const now = new Date();
  
  // Calculate day difference from Monday (0: Mon, 1: Tue, ..., 4: Fri)
  const dayStart = new Date(mondayDate);
  dayStart.setHours(0, 0, 0, 0);
  const nowDayStart = new Date(now);
  nowDayStart.setHours(0, 0, 0, 0);

  const diffDays = Math.round((nowDayStart - dayStart) / (1000 * 60 * 60 * 24));
  
  // Only show if viewed week is the current week and today is Monday - Friday
  if (diffDays >= 0 && diffDays < 5) {
    const currentHour = now.getHours();
    const currentMinute = now.getMinutes();

    // Only if within display range (e.g., 07:00 to 18:00)
    if (currentHour >= startHour && currentHour < endHour) {
      const minutesFromStart = (currentHour - startHour) * 60 + currentMinute;
      const totalMinutes = (endHour - startHour) * 60;
      const percent = minutesFromStart / totalMinutes;

      // Calculate pixel top relative to header
      requestAnimationFrame(() => {
        const header = gridEl.querySelector('.grid-header');
        const headerHeight = header ? header.offsetHeight : 40;
        const totalHeight = gridEl.offsetHeight - headerHeight;
        const topPx = headerHeight + (percent * totalHeight);

        // Remove any existing timeline
        gridEl.querySelectorAll('.timeline-indicator, .timeline-col-highlight').forEach(el => el.remove());

        // Highlight column for today
        const colWidth = (gridEl.offsetWidth - 80) / 5;
        const colLeft = 80 + (diffDays * colWidth);
        const colHighlight = document.createElement('div');
        colHighlight.className = 'timeline-col-highlight';
        colHighlight.style.left = `${colLeft}px`;
        colHighlight.style.width = `${colWidth}px`;
        colHighlight.style.top = `${headerHeight}px`;
        gridEl.appendChild(colHighlight);

        // Timeline line
        const timeline = document.createElement('div');
        timeline.className = 'timeline-indicator';
        timeline.style.top = `${topPx}px`;

        const timeStr = `${String(currentHour).padStart(2, '0')}:${String(currentMinute).padStart(2, '0')}`;
        const badge = document.createElement('div');
        badge.className = 'timeline-badge';
        badge.textContent = timeStr;
        timeline.appendChild(badge);

        gridEl.appendChild(timeline);
      });
    }
  }
}

// --- Modals & Booking Flow ---
function initModals() {
  document.querySelectorAll('[data-close]').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.modal-overlay').forEach(m => m.classList.remove('active'));
    });
  });

  window.addEventListener('click', (e) => {
    if (e.target.classList.contains('modal-overlay')) {
      e.target.classList.remove('active');
    }
  });
}

function openBookingModal(startIso) {
  const modal = document.getElementById('modal-appointment');
  const doctor = state.doctors.find(d => d.id === state.selectedDoctorId);

  document.getElementById('app-form-doctor-name').value = doctor ? `${doctor.title} ${doctor.firstName} ${doctor.lastName}` : '';
  document.getElementById('app-form-doctor-id').value = state.selectedDoctorId;

  // Format datetime-local
  const dt = parseClinicDate(startIso);
  const localIso = formatForDateTimeLocal(dt);
  document.getElementById('app-form-start').value = localIso;
  document.getElementById('app-form-duration').value = state.defaultDuration;

  document.getElementById('app-form-patient-search').value = '';
  document.getElementById('app-form-patient-id').value = '';
  document.getElementById('selected-patient-badge').style.display = 'none';

  modal.classList.add('active');
}

async function openAppointmentDetails(appointmentId) {
  if (!appointmentId) return;

  try {
    const res = await fetch(`${API_BASE}/appointments/${appointmentId}`);
    if (!res.ok) throw new Error('Nepodařilo se načíst detail rezervace');
    const app = await res.json();
    state.selectedAppointment = app;

    document.getElementById('detail-patient-name').textContent = app.patientName;
    document.getElementById('detail-time-span').textContent = `${formatDateTimeCzech(new Date(app.startTime))} – ${formatTimeOnly(new Date(app.endTime))}`;
    document.getElementById('detail-doctor-name').textContent = app.doctorName;
    document.getElementById('detail-patient-phone').textContent = app.patientPhone;
    document.getElementById('detail-patient-rc').textContent = app.patientInsuranceId;
    document.getElementById('detail-reason-box').textContent = app.reasonForVisit ? `Důvod: ${app.reasonForVisit}` : 'Bez poznámky';

    const statusBadge = document.getElementById('detail-status-badge');
    if (app.status === 1) {
      statusBadge.textContent = 'Proběhlo';
      statusBadge.className = 'badge badge-success';
    } else {
      statusBadge.textContent = 'Naplánováno';
      statusBadge.className = 'badge badge-primary';
    }

    document.getElementById('detail-doctor-notes').value = app.doctorNotes || '';

    // Render procedures selection list
    renderProcedureCheckboxes(app.procedures || []);

    document.getElementById('modal-details').classList.add('active');
  } catch (err) {
    alert(err.message);
  }
}

function renderProcedureCheckboxes(currentProcedures) {
  const container = document.getElementById('procedure-selection-list');
  container.innerHTML = '';

  state.procedures.forEach(proc => {
    const existing = currentProcedures.find(p => p.procedureId === proc.id);
    const count = existing ? existing.count : 1;
    const isChecked = !!existing;

    const row = document.createElement('div');
    row.style = 'display: flex; align-items: center; justify-content: space-between; padding: 0.35rem 0; border-bottom: 1px solid var(--border-subtle);';
    row.innerHTML = `
      <label style="display: flex; align-items: center; gap: 0.5rem; font-size: 0.8125rem; cursor: pointer; flex: 1;">
        <input type="checkbox" class="proc-check" data-id="${proc.id}" ${isChecked ? 'checked' : ''}>
        <span><strong>${proc.code}</strong> – ${proc.name} (${proc.points} b.)</span>
      </label>
      <div style="display: flex; align-items: center; gap: 0.35rem;">
        <span style="font-size: 0.75rem; color: var(--text-muted);">Počet:</span>
        <input type="number" class="proc-count form-control" data-id="${proc.id}" value="${count}" min="1" max="10" style="width: 55px; padding: 0.2rem 0.4rem; font-size: 0.8125rem;">
      </div>
    `;
    container.appendChild(row);
  });
}

// --- Event Listeners Setup ---
function setupEventListeners() {
  // Calendar Week Navigation
  document.getElementById('btn-prev-week').addEventListener('click', () => {
    state.currentWeekMonday.setDate(state.currentWeekMonday.getDate() - 7);
    renderCalendar();
  });

  document.getElementById('btn-next-week').addEventListener('click', () => {
    state.currentWeekMonday.setDate(state.currentWeekMonday.getDate() + 7);
    renderCalendar();
  });

  document.getElementById('btn-current-week').addEventListener('click', () => {
    state.currentWeekMonday = getMonday(new Date());
    renderCalendar();
  });

  // Patient live search inside appointment modal
  const patientSearchInput = document.getElementById('app-form-patient-search');
  const dropdown = document.getElementById('patient-search-dropdown');

  let debounceTimer;
  patientSearchInput.addEventListener('input', () => {
    clearTimeout(debounceTimer);
    const query = patientSearchInput.value.trim();
    if (query.length < 2) {
      dropdown.style.display = 'none';
      return;
    }

    debounceTimer = setTimeout(async () => {
      const res = await fetch(`${API_BASE}/patients?search=${encodeURIComponent(query)}`);
      if (res.ok) {
        const list = await res.json();
        dropdown.innerHTML = '';
        if (list.length === 0) {
          dropdown.innerHTML = '<div style="padding: 0.5rem; font-size: 0.8125rem; color: var(--text-muted);">Žádný pacient nenalezen</div>';
        } else {
          list.forEach(p => {
            const item = document.createElement('div');
            item.style = 'padding: 0.5rem 0.75rem; cursor: pointer; border-bottom: 1px solid var(--border-subtle); font-size: 0.8125rem;';
            item.innerHTML = `<strong>${p.lastName} ${p.firstName}</strong> &bull; RČ: ${p.insuranceId} &bull; 📞 ${p.phone}`;
            item.addEventListener('click', () => {
              document.getElementById('app-form-patient-id').value = p.id;
              patientSearchInput.value = '';
              dropdown.style.display = 'none';
              const badge = document.getElementById('selected-patient-badge');
              badge.textContent = `Vybrán: ${p.lastName} ${p.firstName} (${p.insuranceId})`;
              badge.style.display = 'inline-flex';
            });
            dropdown.appendChild(item);
          });
        }
        dropdown.style.display = 'block';
      }
    }, 250);
  });

  // Submit New Appointment
  document.getElementById('appointment-form').addEventListener('submit', async (e) => {
    e.preventDefault();
    const patientId = document.getElementById('app-form-patient-id').value;
    if (!patientId) {
      alert('Vyberte prosím pacienta ze seznamu.');
      return;
    }

    const doctorId = document.getElementById('app-form-doctor-id').value;
    const startStr = document.getElementById('app-form-start').value;
    const duration = parseInt(document.getElementById('app-form-duration').value, 10);
    const reason = document.getElementById('app-form-reason').value;

    const startDate = parseClinicDate(startStr);
    const endDate = new Date(startDate.getTime() + duration * 60000);

    try {
      const res = await fetch(`${API_BASE}/appointments`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          doctorId,
          patientId,
          startTime: formatLocalDateTimeLocal(startDate),
          endTime: formatLocalDateTimeLocal(endDate),
          reasonForVisit: reason
        })
      });

      if (!res.ok) {
        const data = await res.json();
        throw new Error(data.error || 'Rezervaci se nepodařilo vytvořit');
      }

      document.getElementById('modal-appointment').classList.remove('active');
      renderCalendar();
    } catch (err) {
      alert(`Chyba rezervace: ${err.message}`);
    }
  });

  // Cancel Appointment
  document.getElementById('btn-cancel-appointment').addEventListener('click', async () => {
    if (!state.selectedAppointment) return;

    const reason = prompt('Zadejte prosím důvod omluvy / zrušení rezervace (např. omluva po telefonu):', 'Telefonická omluva');
    if (reason === null) return;

    try {
      const res = await fetch(`${API_BASE}/appointments/${state.selectedAppointment.id}/cancel`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ reason })
      });

      if (!res.ok) throw new Error('Nepodařilo se zrušit rezervaci');

      document.getElementById('modal-details').classList.remove('active');
      renderCalendar();
      alert('Rezervace byla zrušena, záznam byl bezpečně přesunut do Knihy zrušení a slot je opět volný.');
    } catch (err) {
      alert(err.message);
    }
  });

  // Save Procedures & Complete
  document.getElementById('btn-save-procedures').addEventListener('click', async () => {
    if (!state.selectedAppointment) return;

    const selectedProcedures = [];
    document.querySelectorAll('.proc-check:checked').forEach(cb => {
      const id = cb.getAttribute('data-id');
      const countInput = document.querySelector(`.proc-count[data-id="${id}"]`);
      const count = countInput ? parseInt(countInput.value, 10) : 1;
      selectedProcedures.push({ procedureId: id, count });
    });

    const notes = document.getElementById('detail-doctor-notes').value;

    try {
      const res = await fetch(`${API_BASE}/appointments/${state.selectedAppointment.id}/procedures`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          procedures: selectedProcedures,
          doctorNotes: notes
        })
      });

      if (!res.ok) {
        const data = await res.json();
        throw new Error(data.error || 'Nepodařilo se uložit výkony');
      }

      document.getElementById('modal-details').classList.remove('active');
      renderCalendar();
      alert('Výkony byly úspěšně vykázány a návštěva byla označena jako proběhlá.');
    } catch (err) {
      alert(err.message);
    }
  });

  // Nearest Free Slot Assistant
  document.getElementById('btn-find-nearest').addEventListener('click', () => {
    const docSelect = document.getElementById('nearest-doctor-select');
    docSelect.innerHTML = '';
    state.doctors.forEach(d => {
      const opt = document.createElement('option');
      opt.value = d.id;
      opt.textContent = `${d.title} ${d.firstName} ${d.lastName}`;
      if (d.id === state.selectedDoctorId) opt.selected = true;
      docSelect.appendChild(opt);
    });

    document.getElementById('nearest-result-box').style.display = 'none';
    document.getElementById('btn-book-nearest').style.display = 'none';
    document.getElementById('modal-nearest').classList.add('active');
  });

  document.getElementById('btn-search-nearest-run').addEventListener('click', async () => {
    const doctorId = document.getElementById('nearest-doctor-select').value;
    const pref = document.getElementById('nearest-time-preference').value;
    const duration = document.getElementById('nearest-duration').value;

    let morningParam = '';
    if (pref === 'morning') morningParam = '&morningOnly=true';
    if (pref === 'afternoon') morningParam = '&morningOnly=false';

    try {
      const res = await fetch(`${API_BASE}/calendar/nearest?doctorId=${doctorId}&durationMinutes=${duration}${morningParam}`);
      if (!res.ok) throw new Error('V nejbližších 30 dnech nebyl nalezen volný termín');
      const slot = await res.json();
      state.nearestFoundSlot = slot;

      const resultBox = document.getElementById('nearest-result-box');
      const resultText = document.getElementById('nearest-result-text');
      resultText.textContent = `${formatDateTimeCzech(slot.startTime)} (${duration} min)`;
      resultBox.style.display = 'block';
      document.getElementById('btn-book-nearest').style.display = 'inline-flex';
    } catch (err) {
      alert(err.message);
    }
  });

  document.getElementById('btn-book-nearest').addEventListener('click', () => {
    if (!state.nearestFoundSlot) return;
    document.getElementById('modal-nearest').classList.remove('active');
    selectDoctor(document.getElementById('nearest-doctor-select').value);
    openBookingModal(state.nearestFoundSlot.startTime);
  });

  // Patients Management
  let patientSearchDebounce;
  document.getElementById('patient-search-input').addEventListener('input', (e) => {
    clearTimeout(patientSearchDebounce);
    patientSearchDebounce = setTimeout(() => {
      loadPatients(e.target.value.trim());
    }, 250);
  });

  const clearPatientFormErrors = () => {
    const errBanner = document.getElementById('p-form-error');
    if (errBanner) {
      errBanner.style.display = 'none';
      errBanner.textContent = '';
    }
    document.querySelectorAll('#new-patient-form .form-control.is-invalid').forEach(el => {
      el.classList.remove('is-invalid');
    });
  };

  document.querySelectorAll('#new-patient-form .form-control').forEach(el => {
    el.addEventListener('input', () => {
      el.classList.remove('is-invalid');
      const errBanner = document.getElementById('p-form-error');
      if (errBanner && !document.querySelector('#new-patient-form .form-control.is-invalid')) {
        errBanner.style.display = 'none';
      }
    });
  });

  document.getElementById('btn-new-patient').addEventListener('click', () => {
    document.getElementById('new-patient-form').reset();
    clearPatientFormErrors();
    document.getElementById('modal-patient').classList.add('active');
  });

  document.getElementById('new-patient-form').addEventListener('submit', async (e) => {
    e.preventDefault();
    clearPatientFormErrors();

    const payload = {
      firstName: document.getElementById('p-form-first-name').value,
      lastName: document.getElementById('p-form-last-name').value,
      insuranceId: document.getElementById('p-form-insurance-id').value,
      birthYear: parseInt(document.getElementById('p-form-birth-year').value, 10),
      phone: document.getElementById('p-form-phone').value,
      email: document.getElementById('p-form-email').value,
      insuranceCompanyCode: document.getElementById('p-form-insurance-code').value,
      note: document.getElementById('p-form-note').value
    };

    try {
      const res = await fetch(`${API_BASE}/patients`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
      });

      if (!res.ok) {
        const data = await res.json();
        throw new Error(data.error || 'Nepodařilo se uložit pacienta');
      }

      document.getElementById('modal-patient').classList.remove('active');
      loadPatients();
    } catch (err) {
      const msg = err.message || 'Nepodařilo se uložit pacienta';
      const errBanner = document.getElementById('p-form-error');
      if (errBanner) {
        errBanner.textContent = `⚠️ ${msg}`;
        errBanner.style.display = 'block';
      }

      const lower = msg.toLowerCase();
      if (lower.includes('rodn') || lower.includes('pojišt') || lower.includes('čísl') || lower.includes('formát')) {
        const field = document.getElementById('p-form-insurance-id');
        field.classList.add('is-invalid');
        field.focus();
      } else if (lower.includes('telefon')) {
        const field = document.getElementById('p-form-phone');
        field.classList.add('is-invalid');
        field.focus();
      } else if (lower.includes('rok') || lower.includes('narozen')) {
        const field = document.getElementById('p-form-birth-year');
        field.classList.add('is-invalid');
        field.focus();
      }
    }
  });

  // Doctor Absence Form
  document.getElementById('absence-form').addEventListener('submit', async (e) => {
    e.preventDefault();
    const doctorId = document.getElementById('absence-doctor').value;
    const startDt = parseClinicDate(document.getElementById('absence-start').value);
    const endDt = parseClinicDate(document.getElementById('absence-end').value);
    const startTime = formatLocalDateTimeLocal(startDt);
    const endTime = formatLocalDateTimeLocal(endDt);
    const reason = document.getElementById('absence-reason').value;

    try {
      const res = await fetch(`${API_BASE}/doctors/${doctorId}/absences`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ startTime, endTime, reason })
      });

      if (!res.ok) throw new Error('Nepodařilo se zaznamenat absenci');
      const list = await res.json();
      renderEmergencyList(list);
      alert(`Absence byla zaevidována. Nalezeno ${list.length} pacientů k obvolání.`);
    } catch (err) {
      alert(err.message);
    }
  });

  // Monthly Report
  document.getElementById('btn-load-report').addEventListener('click', loadMonthlyReport);

  // Cancellation Report Year change
  document.getElementById('cancellation-year-select').addEventListener('change', () => {
    loadCancellationReport();
  });

  // User Settings Save
  document.getElementById('btn-save-settings').addEventListener('click', () => {
    const duration = document.getElementById('setting-slot-duration').value;
    localStorage.setItem('defaultSlotDuration', duration);
    state.defaultDuration = parseInt(duration, 10);

    const themeRadio = document.querySelector('input[name="theme-radio"]:checked');
    if (themeRadio) {
      applyTheme(themeRadio.value);
    }

    alert('Uživatelské nastavení bylo uloženo.');
  });
}

// --- Patients View Logic ---
async function loadPatients(search = '') {
  const tbody = document.getElementById('patients-table-body');
  tbody.innerHTML = '<tr><td colspan="8" style="text-align: center; color: var(--text-muted);">Načítám pacienty...</td></tr>';

  try {
    const res = await fetch(`${API_BASE}/patients?search=${encodeURIComponent(search)}`);
    if (!res.ok) throw new Error('Chyba při načítání pacientů');
    const patients = await res.json();

    tbody.innerHTML = '';
    if (patients.length === 0) {
      tbody.innerHTML = '<tr><td colspan="8" style="text-align: center; color: var(--text-muted);">Žádný pacient nebyl nalezen.</td></tr>';
      return;
    }

    patients.forEach(p => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${p.lastName} ${p.firstName}</strong></td>
        <td><code>${p.insuranceId}</code></td>
        <td>📞 ${p.phone}</td>
        <td>${p.email || '–'}</td>
        <td><span class="badge badge-primary">${p.insuranceCompanyCode}</span></td>
        <td>${p.birthYear}</td>
        <td><small style="color: var(--text-muted);">${p.note || '–'}</small></td>
        <td>
          <button class="btn btn-secondary" style="padding: 0.25rem 0.5rem; font-size: 0.75rem;" onclick="bookDirectlyForPatient('${p.id}', '${p.lastName} ${p.firstName}', '${p.insuranceId}')">
            📅 Objednat
          </button>
        </td>
      `;
      tbody.appendChild(tr);
    });
  } catch (err) {
    tbody.innerHTML = `<tr><td colspan="8" style="color: var(--danger); text-align: center;">${err.message}</td></tr>`;
  }
}

window.bookDirectlyForPatient = (id, name, insuranceId) => {
  switchView('calendar-view');
  openBookingModal(new Date().toISOString());
  document.getElementById('app-form-patient-id').value = id;
  const badge = document.getElementById('selected-patient-badge');
  badge.textContent = `Vybrán: ${name} (${insuranceId})`;
  badge.style.display = 'inline-flex';
};

// --- Absence View Logic ---
function populateAbsenceDoctors() {
  const select = document.getElementById('absence-doctor');
  select.innerHTML = '';
  state.doctors.forEach(d => {
    const opt = document.createElement('option');
    opt.value = d.id;
    opt.textContent = `${d.title} ${d.firstName} ${d.lastName}`;
    select.appendChild(opt);
  });

  const now = new Date();
  document.getElementById('absence-start').value = formatForDateTimeLocal(now);
  const end = new Date(now.getTime() + 4 * 3600000);
  document.getElementById('absence-end').value = formatForDateTimeLocal(end);
}

function renderEmergencyList(list) {
  const tbody = document.getElementById('emergency-table-body');
  tbody.innerHTML = '';

  if (list.length === 0) {
    tbody.innerHTML = '<tr><td colspan="5" style="text-align: center; color: var(--success); padding: 1.5rem;">V tomto období neměl lékař naplánované žádné rezervace.</td></tr>';
    return;
  }

  list.forEach(item => {
    const tr = document.createElement('tr');
    tr.innerHTML = `
      <td><strong>${formatDateTimeCzech(new Date(item.appointmentStartTime))}</strong></td>
      <td>${item.patientFullName}</td>
      <td><a href="tel:${item.patientPhone}" style="color: var(--primary); font-weight: 700; text-decoration: none;">📞 ${item.patientPhone}</a></td>
      <td>${item.reasonForVisit || '–'}</td>
      <td>
        <button class="btn btn-secondary" style="padding: 0.25rem 0.6rem; font-size: 0.75rem;" onclick="openAppointmentDetails('${item.appointmentId}')">
          Zobrazit / Přeplánovat
        </button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

// --- Cancellation Report Logic ---
async function loadCancellationReport() {
  const tbody = document.getElementById('cancellations-table-body');
  tbody.innerHTML = '<tr><td colspan="6" style="text-align: center; color: var(--text-muted);">Načítám statistiku...</td></tr>';

  const year = document.getElementById('cancellation-year-select').value;
  try {
    const res = await fetch(`${API_BASE}/reports/cancellations?year=${year}`);
    if (!res.ok) throw new Error('Nepodařilo se načíst statistiku zrušení');
    const data = await res.json();

    tbody.innerHTML = '';
    if (data.length === 0) {
      tbody.innerHTML = '<tr><td colspan="6" style="text-align: center; color: var(--text-muted); padding: 1.5rem;">V tomto roce nebyly zaevidovány žádné zrušené termíny.</td></tr>';
      return;
    }

    data.forEach(item => {
      const badgeClass = item.totalCancellations >= 3 ? 'badge-danger' : 'badge-primary';
      const reliabilityLabel = item.totalCancellations >= 3 ? '⚠️ Opakovaně nespolehlivý' : 'Běžný pacient';

      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${item.patientLastName} ${item.patientFirstName}</strong></td>
        <td><code>${item.patientInsuranceId}</code></td>
        <td><span class="badge ${badgeClass}">${item.totalCancellations}&times; zrušeno</span></td>
        <td>${formatDateTimeCzech(new Date(item.lastCancelledAt))}</td>
        <td>${reliabilityLabel}</td>
        <td>
          <button class="btn btn-secondary" style="padding: 0.25rem 0.5rem; font-size: 0.75rem;" onclick="toggleCancellationDetails('${item.patientInsuranceId}')">
            Rozbalit historii
          </button>
        </td>
      `;

      const detailsTr = document.createElement('tr');
      detailsTr.id = `details-${item.patientInsuranceId}`;
      detailsTr.style.display = 'none';
      detailsTr.innerHTML = `
        <td colspan="6" style="background: var(--border-subtle); padding: 1rem;">
          <h5 style="margin-bottom: 0.5rem;">Podrobný přehled zrušených termínů:</h5>
          <ul style="margin-left: 1.25rem; font-size: 0.8125rem;">
            ${item.details.map(d => `
              <li>Původní termín: <strong>${formatDateTimeCzech(new Date(d.appointmentDateTime))}</strong> u ${d.doctorName} (vytvořeno: ${formatDateCzech(new Date(d.bookedAt))}, zrušeno: ${formatDateTimeCzech(new Date(d.cancelledAt))}) – <em>Důvod: ${d.reason || 'neuveden'}</em></li>
            `).join('')}
          </ul>
        </td>
      `;

      tbody.appendChild(tr);
      tbody.appendChild(detailsTr);
    });
  } catch (err) {
    tbody.innerHTML = `<tr><td colspan="6" style="color: var(--danger); text-align: center;">${err.message}</td></tr>`;
  }
}

window.toggleCancellationDetails = (insuranceId) => {
  const row = document.getElementById(`details-${insuranceId}`);
  if (row) {
    row.style.display = row.style.display === 'none' ? 'table-row' : 'none';
  }
};

// --- Monthly Insurance Report Logic ---
function populateReportDoctors() {
  const select = document.getElementById('report-doctor');
  select.innerHTML = '';
  state.doctors.forEach(d => {
    const opt = document.createElement('option');
    opt.value = d.id;
    opt.textContent = `${d.title} ${d.firstName} ${d.lastName}`;
    select.appendChild(opt);
  });
}

async function loadMonthlyReport() {
  const doctorId = document.getElementById('report-doctor').value;
  const month = document.getElementById('report-month').value;
  const year = document.getElementById('report-year').value;

  try {
    const res = await fetch(`${API_BASE}/reports/monthly?doctorId=${doctorId}&year=${year}&month=${month}`);
    if (!res.ok) throw new Error('Nepodařilo se vygenerovat měsíční výkaz');
    const data = await res.json();

    document.getElementById('report-summary-doctor').textContent = data.doctorName;
    document.getElementById('report-summary-visits').textContent = data.totalAppointments;
    document.getElementById('report-summary-points').textContent = `${data.totalPoints.toLocaleString('cs-CZ')} b.`;

    const tbody = document.getElementById('report-table-body');
    tbody.innerHTML = '';

    if (data.procedures.length === 0) {
      tbody.innerHTML = '<tr><td colspan="5" style="text-align: center; color: var(--text-muted); padding: 1.5rem;">Za tento měsíc nebyly u vybraného lékaře vykázány žádné výkony.</td></tr>';
    } else {
      data.procedures.forEach(p => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
          <td><strong>${p.procedureCode}</strong></td>
          <td>${p.procedureName}</td>
          <td>${p.totalCount}&times;</td>
          <td>${p.pointsPerUnit} b.</td>
          <td><strong>${p.totalPoints.toLocaleString('cs-CZ')} b.</strong></td>
        `;
        tbody.appendChild(tr);
      });
    }

    document.getElementById('report-results').style.display = 'block';
  } catch (err) {
    alert(err.message);
  }
}

// --- Settings Logic ---
function initSettings() {
  const select = document.getElementById('setting-slot-duration');
  if (select) {
    select.value = state.defaultDuration;
  }
}

// --- Helpers ---
function parseClinicDate(val) {
  if (!val) return new Date();
  if (val instanceof Date) return val;
  // If string does not have timezone offset and is ISO like '2026-11-10T08:00:00'
  if (typeof val === 'string' && val.includes('T') && !val.endsWith('Z') && !val.includes('+')) {
    const parts = val.split(/[-T:]/);
    if (parts.length >= 5) {
      return new Date(
        parseInt(parts[0], 10),
        parseInt(parts[1], 10) - 1,
        parseInt(parts[2], 10),
        parseInt(parts[3], 10),
        parseInt(parts[4], 10),
        parts[5] ? parseInt(parts[5], 10) : 0
      );
    }
  }
  return new Date(val);
}

function formatForDateTimeLocal(d) {
  const dt = parseClinicDate(d);
  const year = dt.getFullYear();
  const month = String(dt.getMonth() + 1).padStart(2, '0');
  const day = String(dt.getDate()).padStart(2, '0');
  const hours = String(dt.getHours()).padStart(2, '0');
  const minutes = String(dt.getMinutes()).padStart(2, '0');
  return `${year}-${month}-${day}T${hours}:${minutes}`;
}

function formatLocalDateTimeLocal(d) {
  const dt = parseClinicDate(d);
  const year = dt.getFullYear();
  const month = String(dt.getMonth() + 1).padStart(2, '0');
  const day = String(dt.getDate()).padStart(2, '0');
  const hours = String(dt.getHours()).padStart(2, '0');
  const minutes = String(dt.getMinutes()).padStart(2, '0');
  const seconds = String(dt.getSeconds()).padStart(2, '0');
  return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}`;
}

function formatDateCzech(d) {
  const dt = parseClinicDate(d);
  return `${dt.getDate()}. ${dt.getMonth() + 1}. ${dt.getFullYear()}`;
}

function formatTimeOnly(d) {
  const dt = parseClinicDate(d);
  return `${String(dt.getHours()).padStart(2, '0')}:${String(dt.getMinutes()).padStart(2, '0')}`;
}

function formatDateTimeCzech(d) {
  const dt = parseClinicDate(d);
  return `${dt.getDate()}. ${dt.getMonth() + 1}. ${dt.getFullYear()} ${formatTimeOnly(dt)}`;
}
