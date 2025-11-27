// ⚠️ Change this to match your API URL/port
const API_BASE_URL = "https://localhost:7076"; // example

const loginForm = document.getElementById("loginForm");
const loginStatus = document.getElementById("loginStatus");
const employeeSection = document.getElementById("employeeSection");
const loadEmployeesBtn = document.getElementById("loadEmployeesBtn");
const employeesOutput = document.getElementById("employeesOutput");

// Check if token already exists
let token = localStorage.getItem("jwtToken");
if (token) {
  showLoggedInState();
}

loginForm.addEventListener("submit", async (e) => {
  e.preventDefault();

  loginStatus.textContent = "Logging in...";
  loginStatus.className = "status";

  const email = document.getElementById("email").value.trim();
  const password = document.getElementById("password").value.trim();

  try {
    const response = await fetch(`${API_BASE_URL}/api/Token`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        email: email,
        password: password,
      }),
    });

    if (!response.ok) {
      const text = await response.text();
      throw new Error(text || "Login failed");
    }

    // const tokenString = await response.json(); // your API returns plain token string
    const tokenString = await response.text(); // <-- read as plain text
    token = tokenString.trim();

    // if your API returns it with quotes (like "eyJ..."), strip them:
    token = token.replace(/^"|"$/g, "");

    token = tokenString;

    // save token in localStorage
    localStorage.setItem("jwtToken", token);

    loginStatus.textContent = "Login successful! Token stored.";
    loginStatus.className = "status success";

    showLoggedInState();
  } catch (err) {
    console.error(err);
    loginStatus.textContent = "Login failed: " + err.message;
    loginStatus.className = "status error";
  }
});

function showLoggedInState() {
  employeeSection.classList.remove("hidden");
}

// Load employees when button clicked
loadEmployeesBtn.addEventListener("click", async () => {
  if (!token) {
    employeesOutput.textContent = "No token found. Please login first.";
    return;
  }

  try {
    const response = await fetch(`${API_BASE_URL}/api/Employee`, {
      method: "GET",
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (!response.ok) {
      const text = await response.text();
      throw new Error(`Error ${response.status}: ${text}`);
    }

    const employees = await response.json();
    employeesOutput.textContent = JSON.stringify(employees, null, 2);
  } catch (err) {
    console.error(err);
    employeesOutput.textContent = "Failed to load employees: " + err.message;
  }
});
