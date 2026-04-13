const API_URL = 'http://localhost:5000/api/bmi';
const STORAGE_KEY = 'bmi_last_result';

const form               = document.getElementById('bmi-form');
const heightInput        = document.getElementById('height');
const weightInput        = document.getElementById('weight');
const ageInput           = document.getElementById('age');
const activitySelect     = document.getElementById('activity');
const calculateBtn       = document.getElementById('calculate-btn');
const resultSection      = document.getElementById('result-section');
const bmiValue           = document.getElementById('bmi-value');
const bmiCategory        = document.getElementById('bmi-category');
const bmiRecommendation  = document.getElementById('bmi-recommendation');
const gaugeMarker        = document.getElementById('gauge-marker');
const mealsSection       = document.getElementById('meals-section');
const mealsGrid          = document.getElementById('meals-grid');
const weeklyPlanSection  = document.getElementById('weekly-plan-section');
const weeklyPlanList     = document.getElementById('weekly-plan-list');
const asideCard          = document.getElementById('aside-card');

const CATEGORY_CLASSES = [
  'category--underweight',
  'category--normal',
  'category--overweight',
  'category--obese',
];

function getSelectedGender() {
  const checked = document.querySelector('input[name="gender"]:checked');
  return checked ? checked.value : '';
}

function clearError(inputEl, errorId) {
  document.getElementById(errorId).textContent = '';
  if (inputEl) inputEl.classList.remove('is-invalid');
}

function setError(inputEl, errorId, message) {
  document.getElementById(errorId).textContent = message;
  if (inputEl) inputEl.classList.add('is-invalid');
}

function validateInputs() {
  let valid = true;

  const height   = parseFloat(heightInput.value);
  const weight   = parseFloat(weightInput.value);
  const age      = parseInt(ageInput.value, 10);
  const gender   = getSelectedGender();
  const activity = activitySelect.value;

  clearError(heightInput,   'height-error');
  clearError(weightInput,   'weight-error');
  clearError(ageInput,      'age-error');
  clearError(null,          'gender-error');
  clearError(activitySelect,'activity-error');

  if (!heightInput.value.trim() || isNaN(height)) {
    setError(heightInput, 'height-error', 'Please enter your height.');
    valid = false;
  } else if (height < 10 || height > 300) {
    setError(heightInput, 'height-error', 'Height must be between 10 and 300 cm.');
    valid = false;
  }

  if (!weightInput.value.trim() || isNaN(weight)) {
    setError(weightInput, 'weight-error', 'Please enter your weight.');
    valid = false;
  } else if (weight <= 0 || weight > 500) {
    setError(weightInput, 'weight-error', 'Weight must be between 1 and 500 kg.');
    valid = false;
  }

  if (!ageInput.value.trim() || isNaN(age)) {
    setError(ageInput, 'age-error', 'Please enter your age.');
    valid = false;
  } else if (age < 1 || age > 120) {
    setError(ageInput, 'age-error', 'Age must be between 1 and 120.');
    valid = false;
  }

  if (!gender) {
    document.getElementById('gender-error').textContent = 'Please select a gender.';
    document.querySelectorAll('.radio-option').forEach(el => el.classList.add('is-invalid-radio'));
    valid = false;
  }

  if (!activity) {
    setError(activitySelect, 'activity-error', 'Please select your activity level.');
    valid = false;
  }

  return valid;
}

function getCategoryClass(category) {
  const map = {
    Underweight: 'category--underweight',
    Normal:      'category--normal',
    Overweight:  'category--overweight',
    Obese:       'category--obese',
  };
  return map[category] ?? '';
}

function bmiToGaugePercent(bmi) {
  const MIN_BMI = 16;
  const MAX_BMI = 40;
  const clamped = Math.min(Math.max(bmi, MIN_BMI), MAX_BMI);
  return ((clamped - MIN_BMI) / (MAX_BMI - MIN_BMI)) * 100;
}

function renderResult(data) {
  bmiValue.textContent = data.bmi;

  CATEGORY_CLASSES.forEach(cls => bmiCategory.classList.remove(cls));
  bmiCategory.textContent = data.category;
  bmiCategory.classList.add(getCategoryClass(data.category));

  bmiRecommendation.textContent = data.recommendation;

  const percent = bmiToGaugePercent(data.bmi);
  gaugeMarker.style.left = `${percent}%`;

  mealsGrid.innerHTML = '';
  if (data.mealSuggestions && data.mealSuggestions.length > 0) {
    mealsSection.hidden = false;
    data.mealSuggestions.forEach(meal => {
      const card = document.createElement('div');
      card.className = 'meal-card';
      card.innerHTML = `
        <span class="meal-card__emoji" aria-hidden="true">${meal.emoji}</span>
        <span class="meal-card__name">${meal.name}</span>
        <span class="meal-card__note">${meal.note}</span>
      `;
      mealsGrid.appendChild(card);
    });
  } else {
    mealsSection.hidden = true;
  }

  weeklyPlanList.innerHTML = '';
  if (data.weeklyPlan && data.weeklyPlan.length > 0) {
    weeklyPlanSection.hidden = false;
    data.weeklyPlan.forEach(day => {
      const li = document.createElement('li');
      li.className = 'plan-day';
      const duration = day.duration && day.duration !== '—'
        ? `<span class="plan-day__duration">${day.duration}</span>`
        : '';
      li.innerHTML = `
        <span class="plan-day__emoji" aria-hidden="true">${day.emoji}</span>
        <span class="plan-day__body">
          <span class="plan-day__header">
            <span class="plan-day__label">${day.day}</span>
            ${duration}
          </span>
          <span class="plan-day__activity">${day.activity}</span>
          <span class="plan-day__focus">${day.focus}</span>
        </span>
      `;
      weeklyPlanList.appendChild(li);
    });
  } else {
    weeklyPlanSection.hidden = true;
  }

  if (resultSection.hidden) {
    resultSection.hidden = false;
  }
  asideCard.hidden = false;

  // Re-trigger animation
  resultSection.style.animation = 'none';
  requestAnimationFrame(() => {
    requestAnimationFrame(() => {
      resultSection.style.animation = '';
    });
  });
}

function loadLastResult() {
  const saved = localStorage.getItem(STORAGE_KEY);
  if (!saved) return;

  try {
    const data = JSON.parse(saved);
    if (data.height)        heightInput.value   = data.height;
    if (data.weight)        weightInput.value   = data.weight;
    if (data.age)           ageInput.value      = data.age;
    if (data.activityLevel) activitySelect.value = data.activityLevel;
    if (data.gender) {
      const radio = document.querySelector(`input[name="gender"][value="${data.gender}"]`);
      if (radio) radio.checked = true;
    }
    if (data.bmi !== undefined) renderResult(data);
  } catch {
    localStorage.removeItem(STORAGE_KEY);
  }
}

function setLoading(state) {
  calculateBtn.disabled = state;
  calculateBtn.classList.toggle('is-loading', state);
}

form.addEventListener('submit', async (e) => {
  e.preventDefault();
  if (!validateInputs()) return;

  const heightCm      = parseFloat(heightInput.value);
  const height        = heightCm / 100;
  const weight        = parseFloat(weightInput.value);
  const age           = parseInt(ageInput.value, 10);
  const gender        = getSelectedGender();
  const activityLevel = activitySelect.value;

  setLoading(true);

  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ height, weight, age, gender, activityLevel }),
    });

    if (!response.ok) {
      const err = await response.json();
      throw new Error(err.error ?? 'Something went wrong. Please try again.');
    }

    const data = await response.json();

    localStorage.setItem(STORAGE_KEY, JSON.stringify({
      height: heightCm, weight, age, gender, activityLevel, ...data
    }));

    renderResult(data);
  } catch (err) {
    alert(`Error: ${err.message}`);
  } finally {
    setLoading(false);
  }
});

// Clear inline errors on input change
[heightInput, weightInput, ageInput].forEach(input => {
  input.addEventListener('input', () => {
    input.classList.remove('is-invalid');
    const errorEl = document.getElementById(`${input.id}-error`);
    if (errorEl) errorEl.textContent = '';
  });
});

document.querySelectorAll('input[name="gender"]').forEach(radio => {
  radio.addEventListener('change', () => {
    document.getElementById('gender-error').textContent = '';
    document.querySelectorAll('.radio-option').forEach(el => el.classList.remove('is-invalid-radio'));
  });
});

activitySelect.addEventListener('change', () => {
  activitySelect.classList.remove('is-invalid');
  document.getElementById('activity-error').textContent = '';
});

const THEME_KEY = 'bmi_theme';
const themeToggle = document.getElementById('theme-toggle');

function applyTheme(theme) {
  document.documentElement.setAttribute('data-theme', theme);
  themeToggle.setAttribute('aria-label', theme === 'dark' ? 'Switch to light mode' : 'Switch to dark mode');
}

const savedTheme = localStorage.getItem(THEME_KEY)
  ?? (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
applyTheme(savedTheme);

themeToggle.addEventListener('click', () => {
  const next = document.documentElement.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
  applyTheme(next);
  localStorage.setItem(THEME_KEY, next);
});

loadLastResult();
