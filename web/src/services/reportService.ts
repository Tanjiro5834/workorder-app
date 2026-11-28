const API_BASE_URL = "http://localhost:5190";

export async function downloadWorkOrdersPdf(token?: string): Promise<void> {
  const headers: HeadersInit = {};
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}/api/reports/work-orders/pdf`, {
    method: "GET",
    headers,
  });

  if (!response.ok) {
    throw new Error(`Failed to export PDF (${response.status})`);
  }

  const blob = await response.blob();
  const url = window.URL.createObjectURL(blob);

  const link = document.createElement("a");
  link.href = url;
  link.download = "WorkOrdersReport.pdf";
  document.body.appendChild(link);
  link.click();

  link.remove();
  window.URL.revokeObjectURL(url);
}
