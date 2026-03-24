const API_BASE_URL = `${window.location.origin}/api`;

const refreshButton = document.getElementById("refreshButton");
const usersList = document.getElementById("usersList");
const groupsList = document.getElementById("groupsList");
const rolesList = document.getElementById("rolesList");
const auditList = document.getElementById("auditList");
const userCount = document.getElementById("userCount");
const groupCount = document.getElementById("groupCount");

refreshButton.addEventListener("click", loadDashboard);
loadDashboard();

async function loadDashboard() {
  refreshButton.disabled = true;
  refreshButton.textContent = "Loading...";

  try {
    const [users, groups, roles, audit] = await Promise.all([
      fetchJson("/users"),
      fetchJson("/groups"),
      fetchJson("/roles"),
      fetchJson("/audit")
    ]);

    renderUsers(users);
    renderGroups(groups);
    renderRoles(roles);
    renderAudit(audit);
  } catch (error) {
    renderError(usersList, error);
    renderError(groupsList, error);
    renderError(rolesList, error);
    renderError(auditList, error);
  } finally {
    refreshButton.disabled = false;
    refreshButton.textContent = "Refresh Data";
  }
}

async function fetchJson(path) {
  const response = await fetch(`${API_BASE_URL}${path}`);
  if (!response.ok) {
    throw new Error(`Request failed: ${response.status}`);
  }

  return response.json();
}

function renderUsers(users) {
  userCount.textContent = users.length;
  usersList.innerHTML = users.length
    ? users.map(user => card(user.displayName, `${user.email} | ${user.status}`, `Roles: ${user.roles.join(", ") || "None"}`)).join("")
    : `<div class="empty-state">No users found.</div>`;
}

function renderGroups(groups) {
  groupCount.textContent = groups.length;
  groupsList.innerHTML = groups.length
    ? groups.map(group => card(group.name, `Permissions: ${group.permissions.join(", ") || "None"}`, `Members: ${group.memberIds.length}`)).join("")
    : `<div class="empty-state">No groups found.</div>`;
}

function renderRoles(roles) {
  rolesList.innerHTML = roles.length
    ? roles.map(role => card(role.name, `Permissions: ${role.permissions.join(", ")}`, role.description)).join("")
    : `<div class="empty-state">No roles found.</div>`;
}

function renderAudit(events) {
  auditList.innerHTML = events.length
    ? events.slice(0, 12).map(entry => card(entry.action, `Actor: ${entry.actorDisplayName}`, `${new Date(entry.timestampUtc).toLocaleString()} | ${entry.targetType}`)).join("")
    : `<div class="empty-state">No audit events found.</div>`;
}

function renderError(element, error) {
  element.innerHTML = `<div class="empty-state">Unable to load data. ${error.message}</div>`;
}

function card(title, subtitle, meta) {
  return `
    <article class="card">
      <h4>${escapeHtml(title)}</h4>
      <p class="meta">${escapeHtml(subtitle)}</p>
      <p class="meta">${escapeHtml(meta)}</p>
    </article>
  `;
}

function escapeHtml(value) {
  return value
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#39;");
}
