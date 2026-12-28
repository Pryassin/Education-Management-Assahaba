import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { beforeEach, expect, test, vi } from 'vitest';
import { api, readSession, saveSession, type Dashboard } from './api';
import { App } from './App';

const dashboard: Dashboard = {
  students: 2, teachers: 1, parents: 0, admins: 1, classes: 1, subjects: 1, lessons: 0, deletionRequests: 1,
  studentsWithoutClass: [{ id: 's2', username: 'ilyas.k', fullName: 'Ilyas Kadiri' }],
  parentsWithoutChildren: [],
  groupsWithoutTeacher: [{ allocationId: 'g1', classId: 'c1', className: 'Class A', subjectId: 'j1', subjectName: 'Arabic' }],
};
const person = { id: 's1', username: 'amine.h', fullName: 'Amine Haddad', role: 'Student', classes: ['Class A'], subjects: [], childrenCount: 0 };

type Answer = { status?: number; body?: unknown };
let answers: Record<string, Answer | ((body: unknown) => Answer)>;
let sent: { request: string; body: unknown }[];

beforeEach(() => {
  sent = [];
  answers = {
    'GET /dashboard': { body: dashboard },
    'GET /lessons': { body: [] },
    'GET /classes': { body: [{ id: 'c1', name: 'Class A' }] },
    'GET /users': { body: { items: [person], page: 1, pageSize: 8, totalCount: 1 } },
    'GET /users/deletion-requests': { body: [{ ...person, userId: 's1', requestedAt: '2026-12-26T10:00:00Z' }] },
  };
  vi.stubGlobal('fetch', async (url: string, options: RequestInit) => {
    const request = `${options.method} ${url.replace('/api', '').split('?')[0]}`;
    const body = options.body ? JSON.parse(options.body as string) : undefined;
    sent.push({ request, body });
    const answer = answers[request];
    const { status = 200, body: result } = typeof answer === 'function' ? answer(body) : (answer ?? { status: 404, body: {} });
    return new Response(result === undefined ? null : JSON.stringify(result), { status });
  });
});

const logIn = () => saveSession({ token: 'token', username: 'admin', fullName: 'Admin', role: 'Admin' });
const open = (path: string) =>
  render(
    <QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}>
      <MemoryRouter initialEntries={[path]}><App /></MemoryRouter>
    </QueryClientProvider>,
  );
const requests = (request: string) => sent.filter((item) => item.request === request);

test('only admins can log in', async () => {
  const user = userEvent.setup();
  const session = { token: 't', username: 'karim', fullName: 'Karim', role: 'Teacher' };
  answers['POST /auth/login'] = () => ({ body: session });
  open('/');
  await user.type(screen.getByLabelText('Username'), 'karim');
  await user.type(screen.getByLabelText('Password'), 'secret1');
  await user.click(screen.getByRole('button', { name: 'Log in' }));
  expect((await screen.findByRole('alert')).textContent).toContain('only for administrators');

  session.role = 'Admin';
  await user.click(screen.getByRole('button', { name: 'Log in' }));
  await screen.findByRole('heading', { name: 'Home' });
});

test('home shows what needs attention', async () => {
  logIn();
  open('/');
  await screen.findByText('1 student has no class');
  screen.getByText('Class A has no Arabic teacher');
  screen.getByText('4 people');
  expect(screen.queryByText(/no child linked/)).toBeNull();
});

test('an old session goes back to the login', async () => {
  logIn();
  answers['GET /dashboard'] = { status: 401 };
  open('/');
  await screen.findByText('Your session has ended. Log in again.');
  expect(sessionStorage.length).toBe(0);
});

test('trying again does not add a person twice', async () => {
  const user = userEvent.setup();
  logIn();
  answers['POST /users/register'] = { body: 'new' };
  answers['POST /enrollments'] = { status: 500, body: {} };
  open('/people?add');
  const dialog = within(await screen.findByRole('dialog'));
  await user.type(dialog.getByLabelText('Full name'), 'Hana Belkacem');
  await user.type(dialog.getByLabelText('Username'), 'hana.b');
  await user.type(dialog.getByLabelText('Password'), 'sample123');
  await dialog.findByRole('option', { name: 'Class A' });
  await user.selectOptions(dialog.getByLabelText('Class'), 'Class A');
  await user.click(dialog.getByRole('button', { name: 'Add person' }));
  await dialog.findByRole('alert');

  answers['POST /enrollments'] = { body: 'enrollment' };
  await user.click(dialog.getByRole('button', { name: 'Add person' }));
  await vi.waitFor(() => expect(screen.queryByRole('dialog')).toBeNull());
  expect(requests('POST /users/register').map((item) => item.body)).toEqual([
    { username: 'hana.b', password: 'sample123', fullName: 'Hana Belkacem', role: 2 },
  ]);
  expect(requests('POST /enrollments').at(-1)?.body).toEqual({ studentId: 'new', classId: 'c1' });
});

test('an account is only deleted after a confirmation', async () => {
  const user = userEvent.setup();
  logIn();
  answers['POST /users/s1/deletion-request/accept'] = {};
  open('/requests');
  await user.click(await screen.findByRole('button', { name: 'Delete the account of Amine Haddad' }));
  const dialog = within(screen.getByRole('dialog'));
  await user.click(dialog.getByRole('button', { name: 'Cancel' }));
  expect(requests('POST /users/s1/deletion-request/accept')).toHaveLength(0);

  await user.click(screen.getByRole('button', { name: 'Delete the account of Amine Haddad' }));
  await user.click(screen.getByRole('button', { name: 'Delete account' }));
  await vi.waitFor(() => expect(requests('POST /users/s1/deletion-request/accept')).toHaveLength(1));
});

test('admins change contact details, and only what they changed is sent', async () => {
  const user = userEvent.setup();
  logIn();
  answers['GET /users/s1'] = {
    body: {
      ...person, email: 'amine@example.com', phoneNumber: null, address: '1 Main St', photoId: null,
      classes: [], groups: [], parents: [], children: [],
    },
  };
  answers['PUT /users/s1'] = {};
  open('/people/s1');
  const form = within(await screen.findByRole('form', { name: 'Contact details' }));
  await user.type(form.getByLabelText('Phone'), '+1 555');
  await user.clear(form.getByLabelText('Address'));
  await user.click(form.getByRole('button', { name: 'Save changes' }));
  await form.findByText('The contact details were saved.');
  expect(requests('PUT /users/s1').at(-1)?.body).toEqual({ fullName: 'Amine Haddad', phoneNumber: '+1 555', address: '' });

  // The second time, only the new change.
  await user.clear(form.getByLabelText('Email'));
  await user.click(form.getByRole('button', { name: 'Save changes' }));
  await form.findByText('The contact details were saved.');
  expect(requests('PUT /users/s1').at(-1)?.body).toEqual({ fullName: 'Amine Haddad', email: '' });
});

test('admins see whether the password of a person was changed', async () => {
  const user = userEvent.setup();
  logIn();
  answers['GET /users/s1'] = {
    body: { ...person, email: null, phoneNumber: null, address: null, photoId: null, classes: [], groups: [], parents: [], children: [] },
  };
  open('/people/s1');
  const password = await screen.findByLabelText('New password');
  const save = screen.getAllByRole('button', { name: 'Save changes' })[0];

  await user.click(save);
  await screen.findByText(/^Nothing was changed/);
  expect(requests('PUT /users/s1')).toHaveLength(0);

  answers['PUT /users/s1'] = { status: 400, body: { detail: 'The password needs at least 8 characters.' } };
  await user.type(password, 'abc');
  await user.click(save);
  await screen.findByText('The password needs at least 8 characters.');
  screen.getByText('The password was not changed.');

  answers['PUT /users/s1'] = {};
  await user.type(password, ' river 72');
  await user.click(save);
  await screen.findByText('The password was changed.');
  expect(requests('PUT /users/s1').at(-1)?.body).toEqual({ fullName: 'Amine Haddad', password: 'abc river 72' });

  await user.type(screen.getByLabelText('Full name'), 'i');
  await user.click(save);
  await screen.findByText('The name was saved. The password was not changed.');
});

test('admins cannot delete their own account', async () => {
  logIn();
  answers['GET /users'] = {
    body: { items: [person, { ...person, id: 'a1', username: 'admin', fullName: 'Admin', role: 'Admin' }], page: 1, pageSize: 8, totalCount: 2 },
  };
  open('/people');
  await screen.findByRole('button', { name: 'Delete Amine Haddad' });
  expect(screen.queryByRole('button', { name: 'Delete Admin' })).toBeNull();
});

test('the language and the dark mode change at once and are kept', async () => {
  const user = userEvent.setup();
  logIn();
  open('/');
  await screen.findByText('1 student has no class');
  await user.click(screen.getByRole('button', { name: 'Français' }));
  screen.getByRole('heading', { name: 'Accueil' });
  screen.getByText('1 élève n’a pas de classe');
  screen.getByRole('link', { name: 'Emploi du temps' });
  expect(document.title).toBe('Accueil | Administration de l’école');
  expect(document.documentElement.lang).toBe('fr');

  await user.click(screen.getByRole('button', { name: 'Mode sombre' }));
  screen.getByRole('button', { name: 'Mode clair' });
  expect(document.documentElement.dataset.theme).toBe('dark');
  expect({ ...localStorage }).toEqual({ 'assahaba-admin-language': 'fr', 'assahaba-admin-theme': 'dark' });
});

test('errors of the backend are translated', async () => {
  const user = userEvent.setup();
  answers['POST /auth/login'] = { status: 401, body: { detail: 'Invalid username or password.' } };
  open('/');
  await user.click(screen.getByRole('button', { name: 'Français' }));
  await user.type(screen.getByLabelText('Nom d’utilisateur'), 'karim');
  await user.type(screen.getByLabelText('Mot de passe'), 'secret1');
  await user.click(screen.getByRole('button', { name: 'Se connecter' }));
  expect((await screen.findByRole('alert')).textContent).toBe('Nom d’utilisateur ou mot de passe incorrect.');
});

test('admins change their own password with the current one', async () => {
  const user = userEvent.setup();
  logIn();
  answers['PUT /profile/password'] = { status: 400, body: { detail: 'The current password is wrong.' } };
  open('/');
  await user.click(screen.getByRole('button', { name: 'Change password' }));
  const dialog = within(screen.getByRole('dialog'));
  await user.type(dialog.getByLabelText('Current password'), 'wrong');
  await user.type(dialog.getByLabelText('New password'), 'blue river 72');
  await user.click(dialog.getByRole('button', { name: 'Save' }));
  expect((await dialog.findByRole('alert')).textContent).toBe('The current password is wrong.');

  answers['PUT /profile/password'] = { body: { token: 'new', username: 'admin', fullName: 'Admin', role: 'Admin' } };
  await user.clear(dialog.getByLabelText('Current password'));
  await user.type(dialog.getByLabelText('Current password'), 'admin123');
  await user.click(dialog.getByRole('button', { name: 'Save' }));
  await screen.findByText('Your password was changed.');
  expect(requests('PUT /profile/password').at(-1)?.body).toEqual({ currentPassword: 'admin123', newPassword: 'blue river 72' });
});

test('admins need a longer password than the others', async () => {
  const user = userEvent.setup();
  logIn();
  open('/people?add');
  const dialog = within(await screen.findByRole('dialog'));
  dialog.getByText('At least 8 characters');
  await user.click(dialog.getByRole('radio', { name: /^Admin/ }));
  dialog.getByText('At least 12 characters');
});

test('the activity shows who changed what, and page by page', async () => {
  const user = userEvent.setup();
  logIn();
  const entry = { id: 21, at: '2026-12-26T10:00:00Z', adminName: 'Admin One', action: 'Changed', kind: 'Person', itemId: 's1', name: 'Amine Haddad', fields: ['Password', 'PhoneNumber'] };
  answers['GET /activity'] = { body: { items: [entry], page: 1, pageSize: 20, totalCount: 21 } };
  open('/activity');
  const row = within(await screen.findByRole('row', { name: /Amine Haddad/ }));
  row.getByText('Admin One');
  row.getByText('Changed');
  row.getByText('Person · Password and Phone');
  screen.getByText('21 changes');

  answers['GET /activity'] = {
    body: { items: [{ ...entry, id: 1, action: 'Deleted', kind: 'ParentLink', name: 'Nadia · Amine', fields: [] }], page: 2, pageSize: 20, totalCount: 21 },
  };
  await user.click(screen.getByRole('button', { name: 'Next' }));
  await screen.findByText('Parent and child');
  expect(screen.getByRole<HTMLButtonElement>('button', { name: 'Next' }).disabled).toBe(true);
});

test('a new password continues with the new session', async () => {
  const user = userEvent.setup();
  logIn();
  answers['PUT /profile/password'] = { body: { token: 'new', username: 'admin', fullName: 'Admin', role: 'Admin' } };
  await api.changePassword('old password', 'new password');
  expect(readSession()?.token).toBe('new');

  open('/');
  await user.click(await screen.findByRole('link', { name: 'People' }));
  await screen.findByText('Amine Haddad');
});

test('too many wrong passwords are explained at once', async () => {
  const user = userEvent.setup();
  answers['POST /auth/login'] = {
    status: 429,
    body: { type: 'Auth.TooManyAttempts', detail: 'Too many wrong passwords. Wait 15 minutes and try again.' },
  };
  open('/');
  await user.type(screen.getByLabelText('Username'), 'admin');
  await user.type(screen.getByLabelText('Password'), 'secret1');
  await user.click(screen.getByRole('button', { name: 'Log in' }));
  expect((await screen.findByRole('alert')).textContent).toContain('Wait 15 minutes');
  expect(requests('POST /auth/login')).toHaveLength(1);
});
