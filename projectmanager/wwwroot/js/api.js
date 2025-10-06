const API_BASE_URL = "/api";

async function fetchJson(url,options = {}){
    try {
        const response = await fetch(url,options);
        if (!response.ok) {
            console.log(`HTTP error. Status: ${response.status}`);
            const errorMessage = Object.values(response).flat().join('\n');
            alert(`Error updating client: ${errorMessage}`);
            console.error('Failed to update client:', response, errorMessage);
        }
        return response.json();
    }catch (error){
        console.log("API call failed", error);
        throw error;
    }
}

function getAllClients(){
    return fetchJson(`${API_BASE_URL}/clients`);
}

function deleteClient(clientId){
    return fetchJson(`${API_BASE_URL}/clients/${clientId}`, {method: "DELETE"});
}

function patchClient(clientId, patchDoc){
    return fetchJson(`${API_BASE_URL}/clients/${clientId}`, {method: "PATCH", headers: {'Content-Type': 'application/json-patch+json'}, body: JSON.stringify(patchDoc)});
}

// projects
function getAllProjects(){
    return fetchJson(`${API_BASE_URL}/projects`);
}

function deleteProject(projectId){
    return fetchJson(`${API_BASE_URL}/projects/${projectId}`, {method: "DELETE"});
}

function patchProject(projectId, patchDoc){
    return fetchJson(`${API_BASE_URL}/projects/${projectId}`, {method: "PATCH", headers: {'Content-Type': 'application/json-patch+json'}, body: JSON.stringify(patchDoc)});
}

// details
function getProjectDetails(projectId){
    return fetchJson(`${API_BASE_URL}/projects/${projectId}`)
}

export const clientApi = {
    getAllClients,
    deleteClient,
    patchClient,
}

export const projectApi = {
    getAllProjects,
    deleteProject,
    patchProject
}

export const projectDetailsApi = {
    getProjectDetails
}