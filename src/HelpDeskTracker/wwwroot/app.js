const form = document.querySelector('#ticket-form');
const list = document.querySelector('#tickets');
const filter = document.querySelector('#filter');
const message = document.querySelector('#message');
let tickets = [];

async function request(url, options) {
  const response = await fetch(url, options);
  if (!response.ok) {
    const body = await response.json().catch(() => ({}));
    throw new Error(body.error || `Request failed (${response.status})`);
  }
  return response.json();
}
function element(tag, text, className) {
  const node = document.createElement(tag);
  node.textContent = text;
  if (className) node.className = className;
  return node;
}
function render() {
  list.replaceChildren();
  const visible = tickets.filter(ticket => filter.value === 'All' || ticket.status === filter.value);
  if (!visible.length) { list.append(element('p', 'No tickets match this view.')); return; }
  for (const ticket of visible) {
    const card = element('article', '', 'ticket');
    card.append(element('h3', ticket.title), element('p', ticket.description),
      element('p', `${ticket.priority} priority • ${new Date(ticket.createdAt).toLocaleString()}`, 'meta'));
    const label = element('label', 'Status:');
    const status = document.createElement('select');
    status.setAttribute('aria-label', `Status for ${ticket.title}`);
    for (const value of ['Open', 'In Progress', 'Resolved']) {
      const option = element('option', value); option.value = value; status.append(option);
    }
    status.value = ticket.status;
    status.addEventListener('change', async () => {
      status.disabled = true;
      try {
        const updated = await request(`/api/tickets/${ticket.id}`, { method: 'PATCH', headers: {'Content-Type': 'application/json'}, body: JSON.stringify({status: status.value}) });
        tickets = tickets.map(item => item.id === updated.id ? updated : item);
        message.textContent = 'Ticket updated.'; render();
      } catch (error) { message.textContent = error.message; status.value = ticket.status; status.disabled = false; }
    });
    label.append(status); card.append(label); list.append(card);
  }
}
form.addEventListener('submit', async event => {
  event.preventDefault(); const button = form.querySelector('button'); button.disabled = true;
  try {
    const ticket = await request('/api/tickets', {method: 'POST', headers: {'Content-Type': 'application/json'}, body: JSON.stringify({title: document.querySelector('#title').value, description: document.querySelector('#description').value, priority: document.querySelector('#priority').value})});
    tickets.unshift(ticket); form.reset(); filter.value = 'All'; render(); message.textContent = 'Ticket created.';
  } catch (error) { message.textContent = error.message; }
  finally { button.disabled = false; }
});
filter.addEventListener('change', render);
request('/api/tickets').then(data => { tickets = data; render(); }).catch(error => { message.textContent = error.message; });
