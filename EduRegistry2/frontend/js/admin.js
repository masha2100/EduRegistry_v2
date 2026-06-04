// js/admin.js
import * as api from './api.js';
import { getSession, logout } from './auth.js';

let user = null;
const CATS = {
  programming:'Програмування', math:'Математика', design:'Дизайн',
  data:'Аналіз даних', networks:'Мережі', security:'Безпека',
};
const DAYS = ['Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'];

export async function initAdmin() {
  user = getSession();
  if (!user || user.role !== 'admin') return (window.location.href = 'index.html');

  document.getElementById('adminName').textContent = user.fullName;
  document.getElementById('btnLogout').addEventListener('click', logout);
  document.getElementById('btnAddCourse').addEventListener('click', handleAddCourse);
  document.getElementById('btnAddDate').addEventListener('click', handleAddDate);

  ['courses','add','students','reviews','leaderboard'].forEach(t =>
    document.getElementById('tab-' + t)?.addEventListener('click', () => switchTab(t)));

  await loadAll();
}

async function loadAll() {
  const [courses, stats, reviews, students] = await Promise.all([
    api.getCourses(),
    api.getAdminStats(),
    api.getAllReviews(),
    api.getAdminStudents()
  ]);
  renderStats(stats);
  renderCoursesTable(courses);
  renderStudentsTable(students);
  renderReviewsTable(reviews);
  populateCourseSelect(courses);
}

// ── STATS ─────────────────────────────────────────────────────────
function renderStats(s) {
  document.getElementById('statCourses').textContent  = s.totalCourses;
  document.getElementById('statStudents').textContent = s.totalStudents;
  document.getElementById('statEnrolls').textContent  = s.totalEnrollments;
  document.getElementById('statReviews').textContent  = s.totalReviews;
  document.getElementById('statRating').textContent   = s.overallAvgRating || '—';

  const catEl = document.getElementById('categoryStats');
  if (catEl) {
    catEl.innerHTML = s.byCategory.map(c => `
      <div class="cat-stat">
        <span class="badge cat-${c.category}">${CATS[c.category] || c.category}</span>
        <span>${c.courseCount} курсів</span>
        <span style="color:var(--muted)">${c.enrollmentCount} записів</span>
      </div>`).join('');
  }
}

// ── COURSES TABLE ─────────────────────────────────────────────────
function renderCoursesTable(courses) {
  const tbody = document.getElementById('coursesBody');
  tbody.innerHTML = courses.map(c => {
    const left = c.maxStudents - c.currentStudents;
    const pct  = Math.round((c.currentStudents / c.maxStudents) * 100);
    const fc   = left === 0 ? 'full' : left <= 3 ? 'low' : '';
    return `<tr>
      <td class="td-title">${c.title}</td>
      <td><span class="badge cat-${c.category}">${CATS[c.category]||c.category}</span></td>
      <td>${c.instructor}</td>
      <td>
        <div style="display:flex;align-items:center;gap:4px">
          <span class="star-on">★</span>
          <b>${c.averageRating || '—'}</b>
          <span style="font-size:11px;color:var(--hint)">(${c.reviewCount})</span>
        </div>
      </td>
      <td>
        <span class="${left===0?'text-danger':''}">${c.currentStudents}/${c.maxStudents}</span>
        <div class="sbar" style="width:80px;margin-top:3px">
          <div class="sfill ${fc}" style="width:${pct}%"></div>
        </div>
      </td>
      <td>
        <button class="btn btn-sm btn-danger"
          onclick="window._deleteCourse(${c.id},'${c.title.replace(/'/g,"\\'")}')">
          Видалити
        </button>
      </td>
    </tr>`;
  }).join('');
}

window._deleteCourse = async (id, title) => {
  if (!confirm(`Видалити курс «${title}»?`)) return;
  await api.deleteCourse(id);
  showToast(`Курс «${title}» видалено.`, 'error');
  await loadAll();
};

// ── ADD COURSE ────────────────────────────────────────────────────
async function handleAddCourse() {
  const title       = document.getElementById('addTitle').value.trim();
  const category    = document.getElementById('addCategory').value;
  const maxStudents = parseInt(document.getElementById('addMax').value);
  const instructor  = document.getElementById('addInstructor').value.trim();
  const description = document.getElementById('addDesc').value.trim();
  const credits     = parseInt(document.getElementById('addCredits').value) || 3;
  const al          = document.getElementById('addCourseAlert');

  if (!title || !instructor || !maxStudents || maxStudents < 1)
    return showAlert(al, "Заповніть усі обов'язкові поля.", 'danger');

  try {
    const course = await api.createCourse(
      { title, category, instructor, description, maxStudents, credits });
    showAlert(al, `Курс «${course.title}» створено! Додайте дати проведення.`, 'success');
    document.getElementById('addDateCourseId').value = course.id;
    ['addTitle','addInstructor','addDesc','addMax','addCredits']
      .forEach(id => { document.getElementById(id).value = ''; });
    await loadAll();
  } catch (err) {
    showAlert(al, err.message, 'danger');
  }
}

// ── ADD DATE ──────────────────────────────────────────────────────
async function handleAddDate() {
  const courseId       = parseInt(document.getElementById('addDateCourseId').value);
  const startDate      = document.getElementById('addDateStart').value;
  const dayOfWeek      = document.getElementById('addDateDay').value;
  const availableSeats = parseInt(document.getElementById('addDateSeats').value);
  const al             = document.getElementById('addDateAlert');

  if (!courseId || !startDate || !availableSeats)
    return showAlert(al, 'Заповніть всі поля дати.', 'danger');

  try {
    await api.addCourseDate({ courseId, startDate, dayOfWeek, availableSeats });
    showAlert(al, 'Дату додано!', 'success');
    document.getElementById('addDateStart').value = '';
    document.getElementById('addDateSeats').value = '';
  } catch (err) {
    showAlert(al, err.message, 'danger');
  }
}

function populateCourseSelect(courses) {
  const sel = document.getElementById('addDateCourseId');
  if (!sel) return;
  const current = sel.value;
  sel.innerHTML = courses.map(c =>
    `<option value="${c.id}" ${c.id == current ? 'selected' : ''}>${c.title}</option>`
  ).join('');
}

// ── STUDENTS TABLE ────────────────────────────────────────────────
function renderStudentsTable(students) {
  const tbody = document.getElementById('studentsBody');
  tbody.innerHTML = students.map(s => `
    <tr>
      <td>
        <div style="display:flex;align-items:center;gap:8px">
          <div class="avatar" style="width:28px;height:28px;font-size:11px">
            ${initials(s.fullName)}
          </div>
          <span>${s.fullName}</span>
        </div>
      </td>
      <td style="color:var(--muted)">${s.email}</td>
      <td>${s.enrollmentCount}</td>
      <td>${s.reviewCount}</td>
      <td style="color:var(--hint)">${s.createdAt.slice(0,10)}</td>
      <td>
        <button class="btn btn-sm"
          onclick="window._showEnrollments(${s.id}, '${s.fullName.replace(/'/g,"\\'")}')">
          Записи
        </button>
      </td>
    </tr>`).join('');
}

window._showEnrollments = async (studentId, name) => {
  const all  = await api.getAllEnrollments();
  const mine = all.filter(e => e.studentId === studentId);

  if (!mine.length) return showToast(`У ${name} немає активних записів.`, 'info');

  const list = mine.map(e => `
    <div style="display:flex;justify-content:space-between;align-items:center;
                padding:8px 0;border-bottom:1px solid var(--border)">
      <span>${e.courseTitle}</span>
      <button class="btn btn-sm btn-success" onclick="window._complete(${e.id})">
        ✓ Завершити
      </button>
    </div>`).join('');

  document.body.insertAdjacentHTML('beforeend', `
    <div id="enrollModal2" style="position:fixed;inset:0;background:rgba(0,0,0,.4);
         display:flex;align-items:center;justify-content:center;z-index:999">
      <div style="background:var(--surface);border-radius:12px;padding:24px;
                  min-width:400px;max-width:560px">
        <div style="display:flex;justify-content:space-between;margin-bottom:16px">
          <b>Записи: ${name}</b>
          <button onclick="document.getElementById('enrollModal2').remove()">✕</button>
        </div>
        ${list}
      </div>
    </div>`);
};

window._complete = async (id) => {
  await api.completeEnrollment(id);
  document.getElementById('enrollModal2')?.remove();
  showToast('Курс завершено!', 'success');
  await loadAll();
};

// ── REVIEWS TABLE ─────────────────────────────────────────────────
function renderReviewsTable(reviews) {
  const tbody = document.getElementById('reviewsBody');
  tbody.innerHTML = reviews.map(r => `
    <tr>
      <td>${r.studentName}</td>
      <td>${r.courseTitle}</td>
      <td>
        <span style="color:var(--star)">${'★'.repeat(r.stars)}${'☆'.repeat(5-r.stars)}</span>
        <b style="margin-left:4px">${r.stars}</b>
      </td>
      <td style="color:var(--muted);max-width:200px">${r.comment || '—'}</td>
      <td style="color:var(--hint)">${r.createdAt.slice(0,10)}</td>
    </tr>`).join('');
}

// ── LEADERBOARD ───────────────────────────────────────────────────
async function loadLeaderboard() {
  const tbody = document.getElementById('leaderboardBody');
  tbody.innerHTML = '<tr><td colspan="3">Завантаження...</td></tr>';
  const data = await api.getLeaderboard();
  tbody.innerHTML = data.map((s, i) => `
    <tr>
      <td><b>${i + 1}</b>${i === 0 ? ' 🥇' : i === 1 ? ' 🥈' : i === 2 ? ' 🥉' : ''}</td>
      <td>${s.fullName}</td>
      <td><b>${s.completedCourses}</b></td>
    </tr>`).join('') || '<tr><td colspan="3">Немає даних</td></tr>';
}

// ── TABS ──────────────────────────────────────────────────────────
function switchTab(tab) {
  ['courses','add','students','reviews','leaderboard'].forEach(t => {
    document.getElementById('tab-' + t)?.classList.toggle('active', t === tab);
    const pane = document.getElementById('pane-' + t);
    if (pane) pane.style.display = t === tab ? 'block' : 'none';
  });
  if (tab === 'leaderboard') loadLeaderboard();
}

// ── HELPERS ───────────────────────────────────────────────────────
function initials(name) {
  return name.split(' ').map(w => w[0]||'').join('').substring(0,2).toUpperCase();
}
function showAlert(el, msg, type) {
  el.textContent   = msg;
  el.className     = `alert alert-${type}`;
  el.style.display = 'block';
  if (type === 'success') setTimeout(() => (el.style.display = 'none'), 4000);
}
function showToast(msg, type) {
  const t = document.getElementById('toast');
  t.textContent   = msg;
  t.className     = `toast toast-${type}`;
  t.style.display = 'block';
  setTimeout(() => (t.style.display = 'none'), 3500);
}