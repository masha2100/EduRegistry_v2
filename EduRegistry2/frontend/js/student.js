// js/student.js
import * as api from './api.js';
import { getSession, logout } from './auth.js';

let user        = null;
let allCourses  = [];
let enrollments = [];
let activeFilter = 'all';

const CATS = {
  programming:'Програмування', math:'Математика', design:'Дизайн',
  data:'Аналіз даних', networks:'Мережі', security:'Безпека',
};
const CAT_COLORS = {
  programming:'#dcfce7:#14532d', math:'#dbeafe:#1e3a8a',
  design:'#fce7f3:#831843', data:'#fef3c7:#78350f',
  networks:'#ede9fe:#4c1d95', security:'#fee2e2:#7f1d1d',
};
function catBadge(cat) {
  const [bg,fg] = (CAT_COLORS[cat]||'#f0f0f0:#333').split(':');
  return `<span style="font-size:11px;font-weight:600;padding:2px 8px;border-radius:5px;
    background:${bg};color:${fg}">${CATS[cat]||cat}</span>`;
}

// ── INIT ──────────────────────────────────────────────────────────
export async function initStudent() {
  user = getSession();
  if (!user || user.role !== 'student') return (window.location.href='index.html');

  document.getElementById('userName').textContent     = user.fullName;
  document.getElementById('userInitials').textContent = initials(user.fullName);
  document.getElementById('btnLogout').addEventListener('click', logout);
  document.getElementById('sortSelect').addEventListener('change', loadCourses);
  document.getElementById('btnSavePrefs').addEventListener('click', savePrefs);

  ['browse','my','rec','ratings','prefs'].forEach(t =>
    document.getElementById('tab-'+t).addEventListener('click', ()=>switchTab(t)));

  // Делегування кліків
  document.addEventListener('click', handleGlobalClick);

  // Синхронізуємо quiz state з window
  window._qa = {};
  window._qm = { qq5: [] };

  await Promise.all([loadCourses(), loadEnrollments()]);
  await loadPrefs();
}

// ── GLOBAL CLICK HANDLER ──────────────────────────────────────────
async function handleGlobalClick(e) {
  const btn = e.target.closest('[data-action]');
  if (!btn) return;
  const a  = btn.dataset.action;
  const id = parseInt(btn.dataset.id) || 0;

  if (a === 'show-detail')   await showCourseDetail(id);
  if (a === 'cancel-course') await cancelByCourse(id);
  if (a === 'cancel-enroll') await cancelEnroll(id);
  if (a === 'enroll-from-detail') {
    document.getElementById('courseDetailModal').style.display = 'none';
    await openEnrollModal(id);
  }
  if (a === 'open-enroll')   await openEnrollModal(id);
  if (a === 'save-rev') await saveReview(parseInt(btn.dataset.cid));
  if (a === 'del-rev')  await delReview(parseInt(btn.dataset.cid));
}

// ── DATA ──────────────────────────────────────────────────────────
async function loadCourses() {
  const sort = document.getElementById('sortSelect')?.value || '';
  const cat  = activeFilter === 'all' ? '' : activeFilter;
  allCourses = await api.getCourses({ category: cat, sort });
  renderPills();
  renderCourses();
  renderStats();
}

async function loadEnrollments() {
  enrollments = await api.getMyEnrollments();
  renderMyCourses();
  renderStats();
}

async function loadPrefs() {
  try {
    const p = await api.getPreferences();
    document.querySelectorAll('#prefCats input').forEach(cb => {
      cb.checked = p.preferredCategories.includes(cb.value);
    });
    document.querySelectorAll('#prefDays input').forEach(cb => {
      cb.checked = p.preferredDays.includes(cb.value);
    });
    document.getElementById('prefNotif').checked = p.notificationsEnabled;
    window._quizDone = p.quizCompleted;
  } catch(e) {}
}

// ── STATS ─────────────────────────────────────────────────────────
function renderStats() {
  const ids = enrollments.map(e => e.courseId);
  document.getElementById('statMine').textContent  = enrollments.length;
  document.getElementById('statAvail').textContent =
    allCourses.filter(c => (c.maxStudents-c.currentStudents)>0 && !ids.includes(c.id)).length;
}

// ── FILTER PILLS ──────────────────────────────────────────────────
function renderPills() {
  const el = document.getElementById('filterPills');
  el.innerHTML = [['all','Усі'],...Object.entries(CATS)]
    .map(([k,l]) => `<button class="pill ${activeFilter===k?'active':''}"
      data-filter="${k}">${l}</button>`).join('');
  el.querySelectorAll('.pill').forEach(b => {
    b.addEventListener('click', () => {
      activeFilter = b.dataset.filter;
      loadCourses();
    });
  });
}

// ── COURSES GRID ──────────────────────────────────────────────────
function renderCourses() {
  const ids  = enrollments.map(e => e.courseId);
  const grid = document.getElementById('courseGrid');
  if (!allCourses.length) {
    grid.innerHTML = '<p class="empty-msg">Курси не знайдено.</p>';
    return;
  }
  grid.innerHTML = allCourses.map(c => {
    const left    = c.maxStudents - c.currentStudents;
    const pct     = Math.round((c.currentStudents/c.maxStudents)*100);
    const enrolled = ids.includes(c.id);
    const fc = left===0?'full':left<=5?'low':'';
    // Кнопка "Записатись" відкриває ДЕТАЛІ КУРСУ, а вже потім дату
    const btn = enrolled
      ? `<button class="btn btn-sm btn-danger" data-action="cancel-course" data-id="${c.id}">Відмінити</button>`
      : left===0
        ? `<button class="btn btn-sm" disabled>Немає місць</button>`
        : `<button class="btn btn-sm btn-success" data-action="show-detail" data-id="${c.id}">Записатись</button>`;
    return `
      <div class="card course-card">
        <div style="display:flex;justify-content:space-between;align-items:flex-start">
          ${catBadge(c.category)}
          <span style="font-size:11px;color:#9e9e9a">${c.credits} cr</span>
        </div>
        <div style="font-size:14px;font-weight:600;margin-top:5px;line-height:1.35">${c.title}</div>
        <div style="font-size:12px;color:#6b6b68">${c.instructor}</div>
        <div style="font-size:11px;color:#6b6b68;margin-top:2px;line-height:1.4">
          ${c.description.substring(0,90)}…
        </div>
        <div style="display:flex;align-items:center;gap:5px;margin-top:4px">
          ${starsHTML(c.averageRating)}
          <span style="font-size:12px;font-weight:700;color:#d97706">
            ${c.averageRating?c.averageRating.toFixed(1):'-'}
          </span>
          <span style="font-size:11px;color:#9e9e9a">
            ${c.reviewCount?`(${c.reviewCount})`:'Немає оцінок'}
          </span>
        </div>
        <div style="display:flex;justify-content:space-between;font-size:11px;color:#6b6b68;margin-top:4px">
          <span>Місця</span>
          <span style="font-weight:600;color:${left===0?'#dc2626':left<=5?'#b45309':'#15803d'}">
            ${left===0?'Повний':`${left} / ${c.maxStudents}`}
          </span>
        </div>
        <div class="sbar"><div class="sfill ${fc}" style="width:${pct}%"></div></div>
        ${enrolled?'<span class="enrolled-badge">Записано</span>':''}
        ${btn}
      </div>`;
  }).join('');
}

// ── COURSE DETAIL MODAL ───────────────────────────────────────────
async function showCourseDetail(courseId) {
  const c = allCourses.find(x => x.id === courseId);
  if (!c) return;

  document.getElementById('cdTitle').textContent = c.title;
  document.getElementById('courseDetailModal').style.display = 'flex';

  const left = c.maxStudents - c.currentStudents;
  const what = (c.whatYouLearn || '').split(';').filter(Boolean);

  document.getElementById('courseDetailContent').innerHTML = `
    <div style="display:flex;gap:8px;align-items:center;margin-bottom:10px;flex-wrap:wrap">
      ${catBadge(c.category)}
      <span style="font-size:12px;color:#6b6b68">${c.credits} кредити ECTS</span>
      <span style="font-size:12px;color:#6b6b68">·</span>
      <span style="font-size:12px;color:#6b6b68">${c.instructor}</span>
    </div>

    <div class="detail-meta-row">
      <div class="detail-meta-item">
        ${starsHTML(c.averageRating)}
        <span style="font-weight:700;color:#d97706">${c.averageRating?c.averageRating.toFixed(1):'—'}</span>
        <span style="color:#9e9e9a">${c.reviewCount?`(${c.reviewCount} відгуків)`:''}</span>
      </div>
      <div class="detail-meta-item">
        👥 <b>${c.currentStudents}</b> студентів записано
      </div>
      <div class="detail-meta-item" style="color:${left<=5?'#dc2626':'#15803d'}">
        📌 Залишилось <b>${left}</b> місць
      </div>
    </div>

    <p style="font-size:13px;color:#1c1c1a;line-height:1.6;margin-bottom:12px">${c.description}</p>

    ${what.length ? `
    <div style="font-size:12px;font-weight:600;color:#6b6b68;text-transform:uppercase;
      letter-spacing:.5px;margin-bottom:6px">Що ти отримаєш</div>
    <ul class="what-learn-list">
      ${what.map(w => `<li>${w}</li>`).join('')}
    </ul>` : ''}

    <button class="btn btn-primary" style="width:100%;margin-top:12px"
            data-action="enroll-from-detail" data-id="${courseId}">
      Обрати дату та записатись →
    </button>`;
}

// ── ENROLL DATE MODAL ─────────────────────────────────────────────
let _selectedDateId = null;

async function openEnrollModal(courseId) {
  const modal   = document.getElementById('enrollModal');
  const content = document.getElementById('enrollContent');
  const c       = allCourses.find(x => x.id === courseId);
  document.getElementById('enrollTitle').textContent = c?.title || 'Обери дату';
  content.innerHTML = '<p style="font-size:13px;color:#6b6b68">Завантаження дат...</p>';
  modal.style.display = 'flex';

  try {
    const [optimal, dates] = await Promise.all([
      api.getOptimalDates(courseId),
      api.getCourseDates(courseId)
    ]);
    const optIds = optimal.map(o => o.date.id);

    content.innerHTML = `
      <p style="font-size:12px;color:#6b6b68;margin-bottom:10px">
        🎯 Оптимальні дати виділено — розраховано на основі ваших уподобань
      </p>
      <div id="dateList">
        ${dates.map(d => {
          const isOpt = optIds.includes(d.id);
          const info  = optimal.find(o => o.date.id === d.id);
          return `<div class="date-option ${isOpt?'date-optimal':''}"
                  data-date-id="${d.id}">
            <div style="display:flex;justify-content:space-between;align-items:center">
              <div>
                <b>${d.startDate}</b>
                <span style="color:#6b6b68;font-size:12px"> · ${d.dayOfWeek}</span>
                ${isOpt?`<span style="font-size:10px;font-weight:600;color:#1d4ed8;
                  background:#dbeafe;padding:1px 6px;border-radius:4px;margin-left:6px">
                  Оптимальна · ${info.score} балів</span>`:''}
              </div>
              <span style="font-size:12px;color:#6b6b68">${d.availableSeats} місць</span>
            </div>
          </div>`;
        }).join('')}
      </div>
      <div id="enrollAlert" style="margin-top:10px"></div>
      <button class="btn btn-primary" style="width:100%;margin-top:12px"
              id="btnConfirmEnroll" disabled>Підтвердити запис</button>`;

    content.querySelectorAll('.date-option').forEach(el => {
      el.addEventListener('click', () => {
        content.querySelectorAll('.date-option')
          .forEach(d => d.classList.remove('selected'));
        el.classList.add('selected');
        _selectedDateId = parseInt(el.dataset.dateId);
        document.getElementById('btnConfirmEnroll').disabled = false;
      });
    });

    document.getElementById('btnConfirmEnroll').addEventListener('click', async () => {
      if (!_selectedDateId) return;
      const btn = document.getElementById('btnConfirmEnroll');
      btn.disabled = true; btn.textContent = 'Записуємо...';
      try {
        const res = await api.enroll(courseId, _selectedDateId);
        modal.style.display = 'none';
        showToast(res.message, 'success');
        _selectedDateId = null;
        await Promise.all([loadCourses(), loadEnrollments()]);
      } catch(err) {
        document.getElementById('enrollAlert').innerHTML =
          `<div class="alert alert-danger" style="display:block">${err.message}</div>`;
        btn.disabled = false; btn.textContent = 'Підтвердити запис';
      }
    });
  } catch {
    content.innerHTML = '<p style="color:#dc2626">Помилка завантаження дат.</p>';
  }
}

// ── MY COURSES ────────────────────────────────────────────────────
function renderMyCourses() {
  const grid  = document.getElementById('myGrid');
  const empty = document.getElementById('noMyCourses');
  if (!enrollments.length) { grid.innerHTML=''; empty.style.display='block'; return; }
  empty.style.display = 'none';
  grid.innerHTML = enrollments.map(e => `
    <div class="card course-card">
      ${catBadge(e.category)}
      <div style="font-size:14px;font-weight:600;margin-top:5px">${e.courseTitle}</div>
      <div style="font-size:12px;color:#6b6b68">${e.instructor}</div>
      <div style="font-size:12px;color:#6b6b68;margin-top:2px">
        📅 <b>${e.startDate}</b> · ${e.dayOfWeek}
      </div>
      <span class="enrolled-badge">Записано</span>
      <div style="display:flex;gap:6px;margin-top:4px">
        <button class="btn btn-sm" onclick="window.switchTab('ratings')">Відгук</button>
        <button class="btn btn-sm btn-danger" data-action="cancel-enroll" data-id="${e.id}">Відмінити</button>
      </div>
    </div>`).join('');
}

async function cancelEnroll(id) {
  await api.cancelEnrollment(id);
  showToast('Запис скасовано.', 'info');
  await Promise.all([loadCourses(), loadEnrollments()]);
}
async function cancelByCourse(cid) {
  const e = enrollments.find(x => x.courseId === cid);
  if (e) await cancelEnroll(e.id);
}

// ── RECOMMENDATIONS ───────────────────────────────────────────────
async function renderRecommendations() {
  if (window._quizDone) {
    document.getElementById('quizSection').style.display  = 'none';
    document.getElementById('recSection').style.display   = 'block';
    try {
      const recs = await api.getRecommendations();
      document.getElementById('statRec').textContent = recs.length;
      renderRecResults(recs);
      renderTrending();
    } catch(e) {
      document.getElementById('quizSection').style.display = 'block';
      document.getElementById('recSection').style.display  = 'none';
    }
  } else {
    document.getElementById('quizSection').style.display = 'block';
    document.getElementById('recSection').style.display  = 'none';
  }
}

function renderRecResults(recs) {
  // Profile tags
  const qa = window._qa || {};
  const qm = window._qm || {};
  const goalMap = {career:"зміна кар'єри",upskill:'розвиток',project:'проєкт',cert:'сертифікат',hobby:'хобі'};
  const carMap  = {frontend:'Frontend',data_scientist:'Data Scientist',designer:'UX/UI',security_eng:'Security',other:'Ще вирішую'};
  const domMap  = {programming:'Розробка',data:'Дані',design:'Дизайн',security:'Безпека',math:'Математика',networks:'Мережі'};

  const tags = [
    goalMap[qa['qq1']]  || '',
    carMap[qa['qq6']]   || '',
    ...(qm['qq5']||[]).map(d=>domMap[d]||d)
  ].filter(Boolean);

  document.getElementById('recTitle').textContent =
    `${recs.length} курсів підібрано спеціально для тебе`;
  document.getElementById('recSub').textContent =
    'На основі твоїх відповідей. Відсоток збігу показує наскільки курс підходить саме тобі.';
  document.getElementById('profileTags').innerHTML =
    tags.map(t=>`<span class="profile-tag">${t}</span>`).join('');

  // Rec cards
  const maxPct = recs[0]?.percentage || 1;
  document.getElementById('recCards').innerHTML = recs.map((r,i) => {
    const barW    = Math.round((r.percentage / maxPct) * 100);
    const barColor = r.percentage >= 70 ? '#15803d' : r.percentage >= 50 ? '#b45309' : '#6b6b68';
    const b        = r.breakdown;

    return `
    <div class="rec-card ${i===0?'top':''}">
      ${i===0?'<div class="rec-top-badge">★ Найкращий збіг</div>':''}
      <div class="rec-header">
        <div style="flex:1">
          ${catBadge(r.category)}
          <div style="font-size:14px;font-weight:600;margin:5px 0 3px;line-height:1.35">${r.title}</div>
          <div style="font-size:12px;color:#6b6b68">${r.instructor} · ${r.availableSeats} місць</div>
          <div style="font-size:12px;color:#6b6b68;margin-top:2px">
            ${starsHTML(r.averageRating)}
            <span style="font-weight:700;color:#d97706">${r.averageRating ? Number(r.averageRating).toFixed(1) : '—'}</span>
          </div>
        </div>
        <div class="pct-circle">
          <div class="rec-pct" style="color:${barColor}">${r.percentage}%</div>
          <div class="rec-pct-label">збіг</div>
        </div>
      </div>

      <div class="rec-bar-bg">
        <div class="rec-bar-fill" style="width:0%;background:${barColor}"
             data-w="${barW}"></div>
      </div>

      <!-- РОЗБИВКА — як розраховано -->
      <div class="breakdown">
        <div class="breakdown-title">Як розраховано</div>
        ${breakdownRow('Рейтинг курсу', b.ratingPct, 25)}
        ${breakdownRow('Популярність', b.popularityPct, 15)}
        ${breakdownRow('Збіг категорії', b.categoryPct, 10)}
        ${breakdownRow('Кар\'єрний трек', b.careerPct, 15)}
        ${breakdownRow('Напрямок (квіз)', b.domainPct, 20)}
        ${breakdownRow('Рівень навчання', b.levelPct, 8)}
      </div>

      <div style="display:flex;flex-wrap:wrap;gap:5px;margin-top:8px">
        <span class="rec-tag tag-g">${r.reason}</span>
        ${r.averageRating>=4.7?'<span class="rec-tag tag-a">★ Топ рейтинг</span>':''}
        ${r.availableSeats<=5?'<span class="rec-tag tag-p">⚡ Мало місць</span>':''}
      </div>

      <div style="display:flex;gap:8px;margin-top:10px">
        <button class="btn btn-sm btn-success" data-action="show-detail" data-id="${r.courseId}">
          Записатись →
        </button>
        <button class="btn btn-sm" data-action="show-detail" data-id="${r.courseId}">
          Деталі курсу
        </button>
      </div>
    </div>`;
  }).join('');

  // Анімація барів
  setTimeout(() => {
    document.querySelectorAll('.rec-bar-fill[data-w]').forEach(el => {
      el.style.width = el.dataset.w + '%';
    });
  }, 100);
}

function breakdownRow(label, val, max) {
  const w = max > 0 ? Math.round((val/max)*100) : 0;
  const color = val > 0 ? '#1c1c1a' : '#e5e3de';
  return `<div class="brow">
    <span class="brow-label">${label}</span>
    <div class="brow-bar"><div class="brow-fill" style="width:${w}%;background:${color}"></div></div>
    <span class="brow-val" style="color:${val>0?'#1c1c1a':'#9e9e9a'}">${val}/${max}</span>
  </div>`;
}

// TRENDING — додаткова фіча (топ по заповненості)
function renderTrending() {
  const trending = [...allCourses]
    .filter(c => c.currentStudents > 0)
    .sort((a,b) => (b.currentStudents/b.maxStudents) - (a.currentStudents/a.maxStudents))
    .slice(0, 5);

  document.getElementById('trendingList').innerHTML = trending.map((c,i) => `
    <div class="trending-card">
      <div class="trending-rank ${i<3?'top3':''}">${i+1}</div>
      <div style="flex:1">
        <div style="font-size:13px;font-weight:500">${c.title}</div>
        <div style="font-size:11px;color:#6b6b68">
          ${Math.round((c.currentStudents/c.maxStudents)*100)}% заповнено ·
          ${c.maxStudents-c.currentStudents} місць лишилось
        </div>
      </div>
      ${catBadge(c.category)}
    </div>`).join('');
}

// ── QUIZ SUBMIT ───────────────────────────────────────────────────
window.qSubmit = async () => {
  const btn = document.getElementById('qn7');
  if (btn) { btn.disabled=true; btn.textContent='Зберігаємо...'; }
  try {
    const dto = {
      goal:    (window._qa||{})['qq1'] || '',
      level:   (window._qa||{})['qq2'] || '',
      time:    (window._qa||{})['qq3'] || '',
      style:   (window._qa||{})['qq4'] || '',
      domains: ((window._qm||{})['qq5']) || [],
      career:  (window._qa||{})['qq6'] || '',
      blocker: (window._qa||{})['qq7'] || '',
    };
    const res = await api.saveQuiz(dto);
    window._quizDone = true;
    document.getElementById('statRec').textContent = res.recommendations?.length||0;
    document.getElementById('quizSection').style.display = 'none';
    document.getElementById('recSection').style.display  = 'block';
    renderRecResults(res.recommendations||[]);
    renderTrending();
    showToast('Квіз завершено! Ось твої курси.','success');
  } catch(err) {
    showToast(err.message,'error');
    const btn2=document.getElementById('qn7');
    if(btn2){btn2.disabled=false;btn2.textContent='Показати мої курси 🎯';}
  }
};

window._retakeQuiz = async () => {
  try { await api.resetQuiz(); } catch(e) {}
  window._quizDone = false;
  window._qa = {};
  window._qm = { qq5: [] };
  document.querySelectorAll('.quiz-opt').forEach(o=>o.classList.remove('selected'));
  document.querySelectorAll('[id^="qn"]').forEach(b=>b.disabled=true);
  document.querySelectorAll('.quiz-step').forEach(s=>s.classList.remove('active'));
  const s1=document.getElementById('qs1');if(s1)s1.classList.add('active');
  const pg=document.getElementById('quizProg');if(pg)pg.style.width='14%';
  document.getElementById('recSection').style.display  = 'none';
  document.getElementById('quizSection').style.display = 'block';
};

// ── RATINGS ───────────────────────────────────────────────────────
async function renderRatings() {
  const el = document.getElementById('ratingsContainer');
  if (!enrollments.length) {
    el.innerHTML='<p class="empty-msg">Запишіться на курс, щоб залишити відгук.</p>';
    return;
  }
  el.innerHTML='<p class="empty-msg">Завантаження...</p>';
  const sums = await Promise.all(enrollments.map(e=>api.getCourseReviews(e.courseId)));

  el.innerHTML = enrollments.map((e,i)=>{
    const s    = sums[i];
    const myR  = s.reviews?.find(r=>r.studentId===user.id);
    const tot  = s.totalCount||0;
    return `
    <div class="card rating-block">
      <div class="rating-block-header">
        <div>
          ${catBadge(e.category)}
          <div style="font-size:15px;font-weight:500;margin-top:5px">${e.courseTitle}</div>
          <div style="font-size:12px;color:#6b6b68">${e.instructor}</div>
        </div>
        ${tot?`<div style="text-align:center">
          <div style="font-size:28px;font-weight:600;color:#d97706">${s.average.toFixed(1)}</div>
          <div>${starsHTML(s.average)}</div>
          <div style="font-size:11px;color:#9e9e9a">${tot} відгуків</div>
        </div>`:''}
      </div>
      ${tot?`<div class="dist-bars">${[5,4,3,2,1].map(v=>{
        const n=s['count'+v]||0,w=tot?Math.round((n/tot)*100):0;
        return `<div class="rbar-row"><span class="rbar-label">${v} ★</span>
          <div class="rbar-track"><div class="rbar-fill" style="width:${w}%"></div></div>
          <span class="rbar-n">${n}</span></div>`;
      }).join('')}</div>`:''}
      <div class="my-rating-form">
        <p class="form-label">Ваша оцінка</p>
        <div class="stars-input" id="stars-${e.courseId}" data-value="${myR?.stars||0}">
          ${[1,2,3,4,5].map(v=>`<span class="star-inp ${v<=(myR?.stars||0)?'on':'off'}"
            data-star="${v}" data-cid="${e.courseId}">★</span>`).join('')}
        </div>
        <textarea id="comment-${e.courseId}" rows="2" style="width:100%;margin-top:8px"
          placeholder="Коментар (необов'язково)">${myR?.comment||''}</textarea>
        <div style="display:flex;gap:8px;margin-top:8px">
          <button class="btn btn-sm btn-primary" data-action="save-rev" data-cid="${e.courseId}">
            Зберегти відгук
          </button>
          ${myR?`<button class="btn btn-sm btn-danger" data-action="del-rev" data-cid="${e.courseId}">
            Видалити
          </button>`:''}
        </div>
      </div>
      ${s.reviews?.length?`<div class="reviews-list">
        <p class="reviews-title">Відгуки студентів</p>
        ${s.reviews.slice(0,4).map(r=>`
          <div class="review-item">
            <div class="review-header">
              <div class="avatar-sm">${initials(r.studentName)}</div>
              <span class="review-name">${r.studentName}</span>
              ${starsHTML(r.stars)}
              <span class="review-date">${r.createdAt.slice(0,10)}</span>
            </div>
            ${r.comment?`<p class="review-comment">${r.comment}</p>`:''}
          </div>`).join('')}
      </div>`:''}
    </div>`;
  }).join('');

  // Star listeners
  document.querySelectorAll('.star-inp').forEach(s => {
    s.addEventListener('mouseenter', ()=>{
      const cid=s.dataset.cid,v=parseInt(s.dataset.star);
      document.querySelectorAll(`#stars-${cid} .star-inp`)
        .forEach((x,i)=>x.className='star-inp '+(i<v?'on':'off'));
    });
    s.addEventListener('mouseleave', ()=>{
      const cid=s.dataset.cid;
      const val=parseInt(document.getElementById(`stars-${cid}`).dataset.value)||0;
      document.querySelectorAll(`#stars-${cid} .star-inp`)
        .forEach((x,i)=>x.className='star-inp '+(i<val?'on':'off'));
    });
    s.addEventListener('click', ()=>{
      const cid=s.dataset.cid,v=parseInt(s.dataset.star);
      document.getElementById(`stars-${cid}`).dataset.value=v;
      document.querySelectorAll(`#stars-${cid} .star-inp`)
        .forEach((x,i)=>x.className='star-inp '+(i<v?'on':'off'));
    });
  });
}

async function saveReview(cid) {
  const stars=parseInt(document.getElementById(`stars-${cid}`).dataset.value);
  if (!stars) return showToast('Оберіть оцінку від 1 до 5.','info');
  const comment=document.getElementById(`comment-${cid}`).value.trim();
  await api.upsertReview(cid,stars,comment);
  showToast('Відгук збережено!','success');
  await renderRatings();
  await loadCourses();
}
async function delReview(cid) {
  await api.deleteReview(cid);
  showToast('Відгук видалено.','info');
  await renderRatings();
  await loadCourses();
}

// ── PREFS ─────────────────────────────────────────────────────────
async function savePrefs() {
  const cats  = [...document.querySelectorAll('#prefCats input:checked')].map(c=>c.value);
  const days  = [...document.querySelectorAll('#prefDays input:checked')].map(c=>c.value);
  const notif = document.getElementById('prefNotif').checked;
  await api.updatePreferences({preferredCategories:cats,preferredDays:days,notificationsEnabled:notif});
  showToast('Уподобання збережено!','success');
}

// ── TABS ──────────────────────────────────────────────────────────
function switchTab(tab) {
  ['browse','my','rec','ratings','prefs'].forEach(t=>{
    document.getElementById('tab-'+t).classList.toggle('active',t===tab);
    document.getElementById('pane-'+t).style.display=t===tab?'block':'none';
  });
  if (tab==='rec')     renderRecommendations();
  if (tab==='ratings') renderRatings();
}
window.switchTab = switchTab;

// ── HELPERS ───────────────────────────────────────────────────────
function initials(n){return n.split(' ').map(w=>w[0]||'').join('').substring(0,2).toUpperCase()}
function starsHTML(v){const f=Math.round(v||0);return`<span class="stars">${[1,2,3,4,5].map(i=>`<span class="${i<=f?'star-on':'star-off'}">★</span>`).join('')}</span>`}
function showToast(msg,type){const t=document.getElementById('toast');t.textContent=msg;t.className=`toast toast-${type}`;t.style.display='block';setTimeout(()=>t.style.display='none',3500)}