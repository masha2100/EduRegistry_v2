// js/teacher.js
import * as api from './api.js';
import { getSession, logout } from './auth.js';

let user                = null;
let myCourses           = [];
let selectedCourseId    = null;
let selectedEnrollments = new Set();

const CATS = {
  programming:'Програмування', math:'Математика', design:'Дизайн',
  data:'Аналіз даних', networks:'Мережі', security:'Безпека',
};

const CAT_COLORS = {
  programming:'#dcfce7:#14532d', math:'#dbeafe:#1e3a8a',
  design:'#fce7f3:#831843',      data:'#fef3c7:#78350f',
  networks:'#ede9fe:#4c1d95',    security:'#fee2e2:#7f1d1d',
};

function catBadge(cat) {
  const [bg, fg] = (CAT_COLORS[cat] || '#f0f0f0:#333').split(':');
  return `<span style="font-size:11px;font-weight:600;padding:2px 8px;
    border-radius:4px;background:${bg};color:${fg}">${CATS[cat] || cat}</span>`;
}

function initials(name) {
  return name.split(' ').map(w => w[0] || '').join('').substring(0, 2).toUpperCase();
}

// ── INIT ──────────────────────────────────────────────────────────
export async function initTeacher() {
  user = getSession();
  if (!user || user.role !== 'teacher') {
    window.location.href = 'index.html';
    return;
  }

  document.getElementById('teacherName').textContent     = user.fullName;
  document.getElementById('teacherInitials').textContent = initials(user.fullName);
  document.getElementById('btnLogout').addEventListener('click', logout);
  document.getElementById('btnAddCourse').addEventListener('click', handleAddCourse);
  document.getElementById('btnAddDate').addEventListener('click', handleAddDate);
  document.getElementById('btnRemoveSelected').addEventListener('click', removeSelected);

  ['courses', 'students', 'add', 'reviews'].forEach(t =>
    document.getElementById('tab-' + t).addEventListener('click', () => switchTab(t)));

  await loadAll();
}

// ── ЗАВАНТАЖЕННЯ ──────────────────────────────────────────────────
async function loadAll() {
  try {
    const [courses, stats] = await Promise.all([
      api.teacherGetCourses(),
      api.teacherGetStats()
    ]);
    myCourses = courses;
    renderStats(stats);
    renderCourses(courses);
    populateSelects(courses);
  } catch (e) {
    showToast('Помилка завантаження даних', 'error');
  }
}

// ── СТАТИСТИКА ────────────────────────────────────────────────────
function renderStats(s) {
  document.getElementById('stCourses').textContent  = s.totalCourses  || 0;
  document.getElementById('stStudents').textContent = s.totalStudents || 0;
  document.getElementById('stReviews').textContent  = s.totalReviews  || 0;
  document.getElementById('stRating').textContent   = s.avgRating     || '—';
}

// ── МОЇ КУРСИ ─────────────────────────────────────────────────────
function renderCourses(courses) {
  const grid  = document.getElementById('teacherCourseGrid');
  const empty = document.getElementById('noCourses');

  if (!courses.length) {
    grid.innerHTML      = '';
    empty.style.display = 'block';
    return;
  }
  empty.style.display = 'none';

  grid.innerHTML = courses.map(c => {
    const left = c.maxStudents - c.currentStudents;
    const pct  = Math.round((c.currentStudents / c.maxStudents) * 100);
    const fc   = left === 0 ? 'full' : left <= 3 ? 'low' : '';

    return `
    <div class="card course-card">
      <div style="display:flex;justify-content:space-between;align-items:flex-start">
        ${catBadge(c.category)}
        <span style="font-size:11px;color:var(--muted)">${c.credits} cr</span>
      </div>
      <div style="font-size:14px;font-weight:600;margin-top:5px">${c.title}</div>
      <div style="font-size:12px;color:var(--muted)">${c.instructor}</div>
      <div style="font-size:11px;color:var(--muted);margin-top:2px">
        ${c.enrollmentCount || 0} студентів · ★ ${c.averageRating || '—'}
      </div>
      <div style="display:flex;justify-content:space-between;font-size:11px;
                  color:var(--muted);margin-top:6px">
        <span>Місця</span>
        <span style="font-weight:600;color:${left===0?'#dc2626':'#15803d'}">
          ${left === 0 ? 'Повний' : `${left} / ${c.maxStudents}`}
        </span>
      </div>
      <div class="sbar"><div class="sfill ${fc}" style="width:${pct}%"></div></div>
      <div style="display:flex;gap:6px;margin-top:8px">
        <button class="btn btn-sm" onclick="window._viewStudents(${c.id})">
          Студенти (${c.enrollmentCount || 0})
        </button>
        <button class="btn btn-sm btn-danger"
                onclick="window._deleteCourse(${c.id},'${c.title.replace(/'/g,"\\'")}')">
          Видалити
        </button>
      </div>
      ${!c.dates || !c.dates.length ? `
        <div style="font-size:11px;color:#b45309;margin-top:4px">
          ⚠ Немає дат — студенти не можуть записатись
        </div>` : `
        <div style="font-size:11px;color:var(--muted);margin-top:4px">
          📅 ${c.dates.map(d => d.startDate + ' (' + d.dayOfWeek + ')').join(', ')}
        </div>`}
    </div>`;
  }).join('');
}

// ── СТУДЕНТИ КУРСУ ────────────────────────────────────────────────
window._viewStudents = async (courseId) => {
  switchTab('students');
  selectedCourseId = courseId;
  selectedEnrollments.clear();
  document.getElementById('btnRemoveSelected').style.display = 'none';

  document.querySelectorAll('.course-pick').forEach(el => {
    el.classList.toggle('active', parseInt(el.dataset.id) === courseId);
  });

  const course = myCourses.find(c => c.id === courseId);
  document.getElementById('studentListTitle').textContent = course?.title || 'Студенти';

  const list = document.getElementById('studentList');
  list.innerHTML = '<p class="empty-msg">Завантаження...</p>';

  try {
    const students = await api.teacherGetStudents(courseId);
    document.getElementById('studentListSub').textContent =
      `${students.length} студентів записано`;

    if (!students.length) {
      list.innerHTML = '<p class="empty-msg">На цей курс ще ніхто не записався.</p>';
      return;
    }

    list.innerHTML = students.map(s => `
      <div class="student-row">
        <input type="checkbox" style="width:16px;height:16px;flex-shrink:0"
               onchange="window._toggleStudent(${s.enrollmentId}, this.checked)"/>
        <div class="avatar" style="width:30px;height:30px;font-size:11px;flex-shrink:0">
          ${initials(s.fullName)}
        </div>
        <div class="student-info">
          <div class="student-name">${s.fullName}</div>
          <div class="student-meta">
            ${s.email} · ${s.startDate} (${s.dayOfWeek})
          </div>
        </div>
        <button class="btn btn-sm btn-danger"
                onclick="window._removeOne(${s.enrollmentId}, '${s.fullName.replace(/'/g,"\\'")}')">
          Відрахувати
        </button>
      </div>`).join('');
  } catch (e) {
    list.innerHTML = `<p class="empty-msg" style="color:#dc2626">${e.message}</p>`;
  }
};

window._toggleStudent = (id, checked) => {
  checked ? selectedEnrollments.add(id) : selectedEnrollments.delete(id);
  document.getElementById('btnRemoveSelected').style.display =
    selectedEnrollments.size > 0 ? 'inline-block' : 'none';
};

window._removeOne = async (enrollId, name) => {
  if (!confirm(`Відрахувати ${name} з курсу?`)) return;
  await api.teacherRemoveStudent(enrollId);
  showToast(`${name} відраховано.`, 'info');
  await loadAll();
  if (selectedCourseId) window._viewStudents(selectedCourseId);
};

async function removeSelected() {
  if (!selectedEnrollments.size) return;
  if (!confirm(`Відрахувати ${selectedEnrollments.size} студентів?`)) return;
  for (const id of selectedEnrollments) {
    await api.teacherRemoveStudent(id);
  }
  selectedEnrollments.clear();
  showToast('Студентів відраховано.', 'info');
  await loadAll();
  if (selectedCourseId) window._viewStudents(selectedCourseId);
}

window._deleteCourse = async (id, title) => {
  if (!confirm(`Видалити курс «${title}»?`)) return;
  await api.teacherDeleteCourse(id);
  showToast(`Курс «${title}» видалено.`, 'error');
  await loadAll();
};

// ── ДОДАТИ КУРС ───────────────────────────────────────────────────
async function handleAddCourse() {
  const title       = document.getElementById('addTitle').value.trim();
  const category    = document.getElementById('addCategory').value;
  const maxStudents = parseInt(document.getElementById('addMax').value);
  const instructor  = document.getElementById('addInstructor').value.trim();
  const description = document.getElementById('addDesc').value.trim();
  const credits     = parseInt(document.getElementById('addCredits').value) || 3;
  const al          = document.getElementById('addCourseAlert');

  if (!title || !maxStudents || maxStudents < 1) {
    return showAlert(al, 'Заповніть назву та кількість місць.', 'danger');
  }

  try {
    const res = await api.teacherCreateCourse({
      title, category, instructor, description, whatYouLearn: '', maxStudents, credits
    });
    showAlert(al, `Курс «${res.title}» створено! Тепер додайте дати.`, 'success');
    ['addTitle', 'addInstructor', 'addDesc', 'addMax']
      .forEach(id => { document.getElementById(id).value = ''; });
    await loadAll();
  } catch (err) {
    showAlert(al, err.message, 'danger');
  }
}

// ── ДОДАТИ ДАТУ ───────────────────────────────────────────────────
async function handleAddDate() {
  const courseId       = parseInt(document.getElementById('addDateCourseId').value);
  const startDate      = document.getElementById('addDateStart').value;
  const dayOfWeek      = document.getElementById('addDateDay').value;
  const availableSeats = parseInt(document.getElementById('addDateSeats').value);
  const al             = document.getElementById('addDateAlert');

  if (!courseId || !startDate || !availableSeats) {
    return showAlert(al, 'Заповніть всі поля дати.', 'danger');
  }

  try {
    await api.teacherAddDate({ courseId, startDate, dayOfWeek, availableSeats });
    showAlert(al, 'Дату додано успішно!', 'success');
    document.getElementById('addDateStart').value = '';
    document.getElementById('addDateSeats').value = '';
    await loadAll();
  } catch (err) {
    showAlert(al, err.message, 'danger');
  }
}

// ── ВІДГУКИ ───────────────────────────────────────────────────────
async function renderReviews() {
  const ratingCards = document.getElementById('ratingCards');
  const allReviews  = document.getElementById('allReviewsList');

  ratingCards.innerHTML = '<p class="empty-msg">Завантаження...</p>';
  allReviews.innerHTML  = '';

  try {
    const summaries = await Promise.all(
      myCourses.map(c =>
        api.getCourseReviews(c.id).then(s => ({ course: c, summary: s }))
      )
    );

    // Картки рейтингу по курсах
    ratingCards.innerHTML = summaries.map(({ course: c, summary: s }) => {
      const avg   = s.average  || 0;
      const total = s.totalCount || 0;
      const stars = [1,2,3,4,5].map(i =>
        `<span style="color:${i<=Math.round(avg)?'#d97706':'#e5e3de'}">★</span>`
      ).join('');

      return `
        <div class="card">
          ${catBadge(c.category)}
          <div style="font-size:13px;font-weight:500;margin-top:6px">${c.title}</div>
          <div style="display:flex;align-items:center;gap:8px;margin-top:8px">
            <span style="font-size:22px;font-weight:500;color:#d97706">
              ${avg ? avg.toFixed(1) : '—'}
            </span>
            <div>
              <div style="font-size:16px">${stars}</div>
              <div style="font-size:11px;color:var(--muted)">${total} відгуків</div>
            </div>
          </div>
          ${total ? `
          <div style="margin-top:10px">
            ${[5,4,3,2,1].map(v => {
              const n = s['count'+v] || 0;
              const w = total ? Math.round((n/total)*100) : 0;
              return `
                <div style="display:flex;align-items:center;gap:6px;margin-bottom:3px">
                  <span style="font-size:11px;color:var(--muted);min-width:24px">${v} ★</span>
                  <div style="flex:1;height:4px;background:#e5e3de;border-radius:2px">
                    <div style="width:${w}%;height:100%;background:#d97706;border-radius:2px"></div>
                  </div>
                  <span style="font-size:11px;color:var(--muted);min-width:16px">${n}</span>
                </div>`;
            }).join('')}
          </div>` :
          '<div style="font-size:12px;color:var(--muted);margin-top:8px">Ще немає відгуків</div>'}
        </div>`;
    }).join('');

    // Всі відгуки разом
    const allRevs = summaries
      .flatMap(({ course: c, summary: s }) =>
        (s.reviews || []).map(r => ({
          ...r,
          courseTitle: c.title,
          category:    c.category
        }))
      )
      .sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));

    if (!allRevs.length) {
      allReviews.innerHTML = '<p class="empty-msg">Відгуків ще немає.</p>';
      return;
    }

    allReviews.innerHTML = allRevs.map(r => {
      const stars = [1,2,3,4,5].map(i =>
        `<span style="color:${i<=r.stars?'#d97706':'#e5e3de'};font-size:13px">★</span>`
      ).join('');
      return `
        <div style="display:flex;align-items:flex-start;gap:10px;padding:10px 0;
                    border-bottom:0.5px solid var(--border)">
          <div class="avatar" style="width:32px;height:32px;font-size:11px;flex-shrink:0">
            ${initials(r.studentName)}
          </div>
          <div style="flex:1">
            <div style="display:flex;align-items:center;gap:8px;flex-wrap:wrap">
              <span style="font-size:13px;font-weight:500">${r.studentName}</span>
              <div>${stars}</div>
              <span style="font-size:11px;color:var(--muted)">${r.createdAt.slice(0,10)}</span>
              <span style="margin-left:auto">${catBadge(r.category)}</span>
            </div>
            <div style="font-size:12px;color:var(--muted);margin-top:2px">${r.courseTitle}</div>
            ${r.comment
              ? `<div style="font-size:13px;margin-top:4px">${r.comment}</div>`
              : ''}
          </div>
        </div>`;
    }).join('');

  } catch (e) {
    ratingCards.innerHTML = `<p class="empty-msg" style="color:#dc2626">${e.message}</p>`;
  }
}

// ── HELPERS ───────────────────────────────────────────────────────
function populateSelects(courses) {
  const pickList = document.getElementById('coursePickList');
  if (pickList) {
    pickList.innerHTML = courses.map(c => `
      <div class="course-pick" data-id="${c.id}"
           onclick="window._viewStudents(${c.id})">
        <div style="font-size:13px;font-weight:500">${c.title}</div>
        <div style="font-size:11px;color:var(--muted);margin-top:2px">
          ${c.enrollmentCount || 0} студентів
        </div>
        <div class="fill-bar">
          <div class="fill-bar-inner"
               style="width:${Math.round((c.currentStudents/c.maxStudents)*100)}%">
          </div>
        </div>
      </div>`).join('');
  }

  const sel = document.getElementById('addDateCourseId');
  if (sel) {
    sel.innerHTML = courses.length
      ? courses.map(c => `<option value="${c.id}">${c.title}</option>`).join('')
      : '<option value="">Спочатку створіть курс</option>';
  }
}

function switchTab(tab) {
  ['courses', 'students', 'add', 'reviews'].forEach(t => {
    document.getElementById('tab-'  + t).classList.toggle('active', t === tab);
    document.getElementById('pane-' + t).style.display = t === tab ? 'block' : 'none';
  });
  if (tab === 'reviews') renderReviews();
}

function showAlert(el, msg, type) {
  el.textContent   = msg;
  el.className     = `alert alert-${type}`;
  el.style.display = 'block';
  if (type === 'success') setTimeout(() => el.style.display = 'none', 4000);
}

function showToast(msg, type) {
  const t = document.getElementById('toast');
  t.textContent   = msg;
  t.className     = `toast toast-${type}`;
  t.style.display = 'block';
  setTimeout(() => t.style.display = 'none', 3500);
}