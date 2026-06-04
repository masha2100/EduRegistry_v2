// js/api.js
const BASE = 'http://localhost:5000/api';
const getToken = () => localStorage.getItem('token');

async function request(url, method = 'GET', body = null) {
  const headers = { 'Content-Type': 'application/json' };
  const token   = getToken();
  if (token) headers['Authorization'] = `Bearer ${token}`;
  const res = await fetch(BASE + url, {
    method, headers, body: body ? JSON.stringify(body) : null
  });
  if (res.status === 401) {
    localStorage.clear();
    window.location.href = 'index.html';
    return;
  }
  if (res.status === 204) return null;
  const data = await res.json();
  if (!res.ok) throw new Error(data.error || 'Помилка сервера');
  return data;
}

// AUTH
export const register = (fn,ln,email,pw,role) =>
  request('/auth/register','POST',{firstName:fn,lastName:ln,email,password:pw,role});
export const login = (email,pw) =>
  request('/auth/login','POST',{email,password:pw});

// COURSES
export const getCourses = (params={}) => {
  const qs = new URLSearchParams(
    Object.fromEntries(Object.entries(params).filter(([,v])=>v))
  ).toString();
  return request('/courses'+(qs?'?'+qs:''));
};
export const getCourse      = id  => request(`/courses/${id}`);
export const getCourseDates = id  => request(`/courses/${id}/dates`);
export const createCourse   = dto => request('/courses','POST',dto);
export const addCourseDate  = dto => request('/courses/dates','POST',dto);
export const deleteCourse   = id  => request(`/courses/${id}`,'DELETE');

// ENROLLMENTS
export const getMyEnrollments = ()        => request('/enrollments');
export const getOptimalDates  = courseId  => request(`/enrollments/optimal-dates/${courseId}`);
export const enroll           = (cid,did) => request('/enrollments','POST',{courseId:cid,dateId:did});
export const cancelEnrollment = id        => request(`/enrollments/${id}`,'DELETE');

// REVIEWS
export const getCourseReviews = cid             => request(`/reviews?courseId=${cid}`);
export const getAllReviews     = ()              => request('/reviews/all');
export const upsertReview     = (cid,stars,com) => request('/reviews','POST',{courseId:cid,stars,comment:com});
export const deleteReview     = cid             => request(`/reviews/${cid}`,'DELETE');

// RECOMMENDATIONS
export const getRecommendations = () => request('/recommendations');

// PREFERENCES + QUIZ
export const getPreferences    = ()    => request('/preferences');
export const updatePreferences = dto   => request('/preferences','PUT',dto);
export const saveQuiz          = dto   => request('/preferences/quiz','POST',dto);
export const resetQuiz         = ()    => request('/preferences/quiz','DELETE');

// TEACHER
export const teacherGetStats      = ()        => request('/teacher/stats');
export const teacherGetCourses    = ()        => request('/teacher/courses');
export const teacherGetStudents   = cid       => request(`/teacher/courses/${cid}/students`);
export const teacherCreateCourse  = dto       => request('/teacher/courses','POST',dto);
export const teacherUpdateCourse  = (id,dto)  => request(`/teacher/courses/${id}`,'PUT',dto);
export const teacherDeleteCourse  = id        => request(`/teacher/courses/${id}`,'DELETE');
export const teacherAddDate       = dto       => request('/teacher/courses/dates','POST',dto);
export const teacherRemoveStudent = id        => request(`/teacher/enrollments/${id}`,'DELETE');
export const teacherSendMessage   = dto       => request('/teacher/message','POST',dto);