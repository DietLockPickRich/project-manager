import {projectDetailsApi} from "./api.js";

document.addEventListener("DOMContentLoaded", () => {
    console.log("Whole page is loaded");
    
    const workLogListTbody = document.getElementById("worklogListTbody");
    
    //todo: rename function name to something like `render page` or whatever
    async function loadWorkLogs() {
        try {
            const projectId = await getProjectId();
            console.log(projectId);
            const data = await projectDetailsApi.getProjectDetails(projectId);
            renderWorklogs(data.project.workLogs);
            const projectDataString = JSON.stringify(data.project)
            console.log(projectDataString)
            console.log(data.project.projectName)
            
            renderProjectHeader(data.project);
        }catch (error) {
            console.error("Failed to fetch worklogs", error);
            workLogListTbody.innerHTML = `<tr><td colspan='4' class='text-danger'>Failed to load data ${error.message}</td></tr>`;
        }
    }
    
    function renderWorklogs(worklogs) {
        let tableHtml = '';
        if (worklogs.length === 0){
            tableHtml = "<tr><td colspan='7'>No worklogs found.</td></tr>";
        } else {
            worklogs.forEach(worklog => {
                tableHtml += `
                <tr data-worklog-id="${worklog.id}">
                    <td class="content" id="dateOfWork">${worklog.dateOfWork}</td>
                    <td class="content" id="description">${worklog.description}</td>
                    <td class="content" id="hoursBilled">${worklog.hoursBilled}</td>
                    <td class="content" id="hourlyRate">${worklog.hourlyRate}</td>
                    <td class="content" id="totalAmountBilled">${worklog.hoursBilled * worklog.hourlyRate}</td>
                    <td>
                        <button type="button" class="btnn btn-edit" data-bs-toggle="modal" data-bs-target="#exampleModal"></button>
                        <button type="button" class="btnn btn-delete"></button>
                    </td>
                </tr>
                `;
            })
        }
        workLogListTbody.innerHTML = tableHtml;
    }
    
    async function getProjectId(){
        const url = window.location.href;
        return url.charAt(url.length - 1);
    }

    const projectNameh2 = document.getElementById("projectName");
    const clientNameSpan = document.getElementById("clientName");
    const projectNumberSpan = document.getElementById("projectNumber");
    const projectStatusSpan = document.getElementById("projectStatus");
    const projectBudgetSpan = document.getElementById("projectBudget");
    const summaryTotalHoursSpan = document.getElementById("summaryTotalHours");
    const summaryTotalAmountSpan = document.getElementById("summaryTotalAmount");
    
    async function renderProjectHeader(projectValues){
        projectNameh2.innerText = projectValues.projectName;
        clientNameSpan.innerText = projectValues.clientName;
        projectNumberSpan.innerText = projectValues.projectNumber;
        projectStatusSpan.innerText = projectValues.status;
        projectBudgetSpan.innerText = projectValues.budget;
        summaryTotalHoursSpan.innerText = projectValues.totalHoursBilled;
        summaryTotalAmountSpan.innerText = projectValues.totalAmountBilled;
    }
    loadWorkLogs();
})