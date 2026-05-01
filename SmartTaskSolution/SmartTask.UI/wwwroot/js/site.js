// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
async function login() {
    let username = document.getElementById("username").value;
    let password = document.getElementById("password").value;

    let res = await fetch("/api/auth/login?username=" + username + "&password=" + password, {
        method: "POST"
    });

    let token = await res.text();
    localStorage.setItem("token", token);

    window.location.href = "/Dashboard";
}

async function addTask() {
    let title = document.getElementById("taskTitle").value;

    await fetch("/api/task?title=" + title, {
        method: "POST",
        headers: {
            "Authorization": "Bearer " + localStorage.getItem("token")
        }
    });

    loadTasks();
}

async function loadTasks() {
    let res = await fetch("/api/task", {
        headers: {
            "Authorization": "Bearer " + localStorage.getItem("token")
        }
    });

    let data = await res.json();

    let html = "";
    data.forEach(t => {
        html += `<li>${t.title} - ${t.status}</li>`;
    });

    document.getElementById("taskList").innerHTML = html;
}

window.onload = loadTasks;
function showToast(message) {
    let toast = document.createElement("div");
    toast.innerText = message;

    toast.style.position = "fixed";
    toast.style.bottom = "20px";
    toast.style.right = "20px";
    toast.style.background = "#333";
    toast.style.color = "#fff";
    toast.style.padding = "10px 20px";
    toast.style.borderRadius = "8px";
    toast.style.zIndex = "999";

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.remove();
    }, 3000);
}
if (t.status === "Pending") {
    showToast("⚠ Pending Task: " + t.title);
}