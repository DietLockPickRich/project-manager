import {projectApi} from "./api.js";

document.addEventListener("DOMContentLoaded", function() {
    console.log("Whole page is loaded");
    
    const projectListTbody = document.getElementById("projectListTbody");

    async function loadProjects() {
        try {
            const data = await projectApi.getAllProjects();

            renderProjects(data.projects);
        } catch (error) {
            console.error("Failed to fetch clients", error);
            projectListTbody.innerHTML = `<tr><td colspan='4' class='text-danger'>Failed to load data ${error.message }</td></tr>`;
        }
    }

    function renderProjects(projects) {
        let tableHtml = "";
        if (projects.length === 0) {
            tableHtml = "<tr><td colspan='7'>No clients found.</td></tr>";
        } else {
            projects.forEach(project => {
                tableHtml +=  `
                <tr data-project-id="${project.id}">
                    <td class="content" id="projectId">${project.id}</td>
                    <td class="content" id="projectName"><a href="/Projects/Details/${project.id}">${project.projectName}</a></td>
                    <td class="content" id="projectNumber">${project.projectNumber}</td>
                    <td class="content" id="clientName">${project.clientName}</td>
                    <td class="content" id="status">${project.status}</td>
                    <td class="content" id="hoursTotal">${project.hoursTotal}</td>
                    <td class="content" id="budget">${project.budget}</td>
                    <td>
                    <button type="button" class="btnn btn-edit" data-bs-toggle="modal" data-bs-target="#exampleModal"></button>
                    <button type="button" class="btnn btn-delete"></button>
                    </td>
                </tr>
            `;
            });
        }
        projectListTbody.innerHTML = tableHtml;
    }

    async function deleteProject(projectId){
        try {
            await projectApi.deleteProject();
            const element = document.querySelector(`tr[data-project-id="${projectId}"]`)
            await element.remove();
            console.log(`Deleted Client ${projectId}`);
        }catch (error) {
            console.log("Failed to delete client", error);
        }
    }

    //todo: implement patching functionality. So it does a patch request to the server by taking the values out of the textboxes. I think I don't have to send the whole Client to the server. But I also think that I would have to check on the frontend if something changed, so I can send just the thing that changed.
    //todo: add css styling for btn-save

    //todo: savebutton ist noch nicht ganz fertig
    const saveButton = document.getElementById("saveButton");
    saveButton.addEventListener("click", async function(event){
        const projectId = modalProjectId;
        const originalValues = modalOriginalValues;
        const patchDoc = [];

        const projectName = inputProjectName.value;
        const projectNumber = inputProjectNumber.value;
        const clientName = inputClientName.value;
        const status = inputStatus.value;
        const budget = inputBudget.value;
        
        //todo: clientNames und status sollte vielleicht drop-down sein
        if (originalValues.projectName !== projectName) {
            patchDoc.push({ op: "replace", path: "/ProjectName", value: projectName });
        }

        if (originalValues.projectNumber !== projectNumber) {
            patchDoc.push({ op: "replace", path: "/ProjectNumber", value: projectNumber });
        }

        if (originalValues.status !== status) {
            if (status){
                patchDoc.push({ op: "replace", path: "/Status", value: status });
            } else {
                patchDoc.push({ op: "remove", path: "/Status" });
            }
        }

        if (originalValues.budget !== budget) {
            if (budget){
                patchDoc.push({ op: "replace", path: "/Budget", value: budget });
            } else {
                patchDoc.push({ op: "remove", path: "/Budget" });
            }
        }

        if (patchDoc.length === 0){
            console.log("No changes, patching nothing.")
        }

        try {
            const data = await projectApi.patchProject(projectId, patchDoc);
            location.reload();
                // todo: don't reload the whole page. Change the data dynamically.
                location.reload();
        } catch (error) {
            alert('A network error occurred. Please try again.');
            console.error('Fetch error:', error);
        }
    });

    projectListTbody.addEventListener("click", function(event){
        if (event.target.classList.contains("btn-delete")){
            const row = event.target.closest("tr");
            const projectId = row.dataset.projectId;
            console.log("projectId: " + projectId);
            deleteProject(projectId);
        }
    })

    const editModal = document.getElementById('exampleModal');
    const inputProjectName = document.getElementById('inputProjectName');
    const inputProjectNumber = document.getElementById('inputProjectNumber');
    const inputClientName = document.getElementById('inputClientName');
    const inputStatus = document.getElementById('inputStatus');
    const inputBudget = document.getElementById('inputBudget');
    let modalProjectId;
    let modalOriginalValues;

    editModal.addEventListener('show.bs.modal', function (event) {
        const button = event.relatedTarget;
        const row = button.closest('tr');
        const projectId = row.dataset.projectId;
        modalProjectId = projectId;

        const projectName = row.querySelector('#projectName').textContent.trim();
        const projectNumber = row.querySelector('#projectNumber').textContent.trim();
        const clientName = row.querySelector('#clientName').textContent.trim();
        const status = row.querySelector('#status').textContent.trim();
        const budget = row.querySelector('#budget').textContent.trim();

        inputProjectName.value = projectName;
        inputProjectNumber.value = projectNumber;
        inputClientName.value = clientName;
        inputStatus.value = status;
        inputBudget.value = budget;

        modalOriginalValues = {
            projectName: projectName,
            projectNumber: projectNumber,
            clientName: clientName,
            status: status,
            budget: budget
        };
        const modalTitle = editModal.querySelector('.modal-title');
        modalTitle.textContent = `Editing Project: ${projectName} (ID: ${projectId})`;
    });
    loadProjects();
})
//todo: change css to flexbox or whatever. Something easy and kind of okay working