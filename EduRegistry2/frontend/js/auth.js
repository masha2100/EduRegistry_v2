// js/auth.js
import * as api from './api.js';

let currentRole = 'student';

const ROLE_DESC = {
  student: 'Переглядаю каталог та записуюсь на курси',
  teacher: 'Створюю курси та керую своїми студентами',
};

export function initAuth() {
  const user = getSession();
  if (user) { redirect(user.role); return; }

  document.getElementById('roleStudent')
    .addEventListener('click', () => setRole('student'));
  document.getElementById('roleTeacher')
    .addEventListener('click', () => setRole('teacher'));
  document.getElementById('tabLogin')
    .addEventListener('click', () => setTab('login'));
  document.getElementById('tabRegister')
    .addEventListener('click', () => setTab('register'));
  document.getElementById('btnLogin')
    .addEventListener('click', handleLogin);
  document.getElementById('btnRegister')
    .addEventListener('click', handleRegister);

  // Enter для швидкого входу
  document.getElementById('loginPassword')
    .addEventListener('keydown', e => { if (e.key === 'Enter') handleLogin(); });
  document.getElementById('regConfirm')
    .addEventListener('keydown', e => { if (e.key === 'Enter') handleRegister(); });

  // Валідація пошти в реальному часі при реєстрації
  document.getElementById('regEmail')
    .addEventListener('input', () => validateEmailField('regEmail', 'emailHint'));
  document.getElementById('loginEmail')
    .addEventListener('input', () => clearHint('loginEmailHint'));
}

// ── ROLE ──────────────────────────────────────────────────────────
function setRole(role) {
  currentRole = role;
  document.getElementById('roleStudent')
    .classList.toggle('active', role === 'student');
  document.getElementById('roleTeacher')
    .classList.toggle('active', role === 'teacher');
  const desc = document.getElementById('roleDesc');
  if (desc) desc.textContent = ROLE_DESC[role] || '';
  clearAlert();
}

// ── TABS ──────────────────────────────────────────────────────────
function setTab(tab) {
  document.getElementById('tabLogin')
    .classList.toggle('active', tab === 'login');
  document.getElementById('tabRegister')
    .classList.toggle('active', tab === 'register');
  document.getElementById('loginForm').style.display =
    tab === 'login' ? 'block' : 'none';
  document.getElementById('registerForm').style.display =
    tab === 'register' ? 'block' : 'none';
  clearAlert();
}

// ── LOGIN ─────────────────────────────────────────────────────────
async function handleLogin() {
  const email    = document.getElementById('loginEmail').value.trim();
  const password = document.getElementById('loginPassword').value;

  // Валідація
  if (!email || !password) {
    return showAlert('Заповніть усі поля.', 'danger');
  }
  if (!isValidEmail(email)) {
    return showAlert('Невірний формат email. Приклад: name@gmail.com', 'danger');
  }

  setLoading('btnLogin', true);
  try {
    const res = await api.login(email, password);
    saveSession(res);
    redirect(res.role);
  } catch (err) {
    // Сервер повернув 401 — невірні дані
    showAlert('Невірний email або пароль. Перевірте дані.', 'danger');
  } finally {
    setLoading('btnLogin', false);
  }
}

// ── REGISTER ──────────────────────────────────────────────────────
async function handleRegister() {
  const firstName = document.getElementById('regFirstName').value.trim();
  const lastName  = document.getElementById('regLastName').value.trim();
  const email     = document.getElementById('regEmail').value.trim();
  const password  = document.getElementById('regPassword').value;
  const confirm   = document.getElementById('regConfirm').value;

  // 1. Перевірка порожніх полів
  if (!firstName || !email || !password) {
    return showAlert("Заповніть усі обов'язкові поля.", 'danger');
  }

  // 2. Перевірка формату email
  if (!isValidEmail(email)) {
    return showAlert(
      'Невірний формат email. Має містити @ та домен, наприклад: name@gmail.com',
      'danger'
    );
  }

  // 3. Перевірка довжини пароля
  if (password.length < 6) {
    return showAlert('Пароль має бути мінімум 6 символів.', 'danger');
  }

  // 4. Перевірка співпадіння паролів
  if (password !== confirm) {
    return showAlert('Паролі не збігаються. Введіть однаковий пароль.', 'danger');
  }

  setLoading('btnRegister', true);
  try {
    const res = await api.register(firstName, lastName, email, password, currentRole);
    saveSession(res);
    redirect(res.role);
  } catch (err) {
    // Сервер повернув 409 — email вже існує
    if (err.message.includes('вже') || err.message.includes('exist')) {
      showAlert(
        `Користувач з поштою ${email} вже зареєстрований. Спробуйте увійти.`,
        'danger'
      );
    } else {
      showAlert(err.message, 'danger');
    }
  } finally {
    setLoading('btnRegister', false);
  }
}

// ── HELPERS ───────────────────────────────────────────────────────

// Перевірка формату email через RegEx
function isValidEmail(email) {
  const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return re.test(email);
}

// Підказка під полем email в реальному часі
function validateEmailField(inputId, hintId) {
  const val  = document.getElementById(inputId).value.trim();
  const hint = document.getElementById(hintId);
  if (!hint) return;

  if (!val) {
    hint.textContent = '';
    hint.style.color = '';
    return;
  }

  if (isValidEmail(val)) {
    hint.textContent = '✓ Email виглядає правильно';
    hint.style.color = '#15803d';
  } else {
    hint.textContent = '✗ Невірний формат. Приклад: name@gmail.com';
    hint.style.color = '#dc2626';
  }
}

function clearHint(hintId) {
  const el = document.getElementById(hintId);
  if (el) el.textContent = '';
}

function showAlert(msg, type) {
  const el = document.getElementById('authAlert');
  el.textContent   = msg;
  el.className     = `alert alert-${type}`;
  el.style.display = 'block';
}

function clearAlert() {
  const el = document.getElementById('authAlert');
  if (el) el.style.display = 'none';
}

function setLoading(id, loading) {
  const btn  = document.getElementById(id);
  const labels = { btnLogin: 'Увійти', btnRegister: 'Зареєструватись' };
  if (!btn) return;
  btn.disabled    = loading;
  btn.textContent = loading ? 'Завантаження...' : labels[id];
}

export function getSession() {
  const raw = localStorage.getItem('user');
  return raw ? JSON.parse(raw) : null;
}

export function logout() {
  localStorage.clear();
  window.location.href = 'index.html';
}

function saveSession(res) {
  localStorage.setItem('token', res.token);
  localStorage.setItem('user', JSON.stringify({
    id:       res.id,
    fullName: res.fullName,
    email:    res.email,
    role:     res.role
  }));
}

function redirect(role) {
  window.location.href = role === 'teacher' ? 'teacher.html' : 'student.html';
}