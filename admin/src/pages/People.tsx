import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useRef, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router';
import { api, minPassword, type PersonRow, type Role, type Session } from '../api';
import { Icon } from '../components/Icon';
import {
  Chips, ConfirmDialog, FormDialog, IconButton, Loaded, PageHeader, PersonCell, SelectField, Tag, TextField, useChange,
  useDelayed,
} from '../components/ui';
import { plural, t, type Text } from '../settings';

const filters: { value: Role | 'All'; label: Text }[] = [
  { value: 'All', label: 'All' },
  { value: 'Student', label: 'Students' },
  { value: 'Teacher', label: 'Teachers' },
  { value: 'Parent', label: 'Parents' },
  { value: 'Admin', label: 'Admins' },
];
export const roleColors: Record<Role, string> = { Student: 'blue', Teacher: 'purple', Parent: 'red', Admin: 'green' };

export function People({ session }: { session: Session }) {
  const navigate = useNavigate();
  const [params, setParams] = useSearchParams();
  const role = filters.find((filter) => filter.value === params.get('role'))?.value ?? 'All';
  const [text, setText] = useState('');
  const search = useDelayed(text.trim());
  // The page belongs to one filter and search: with another one, it starts at 1 again.
  const [position, setPosition] = useState({ list: '', page: 1 });
  const list = `${role} ${search}`;
  const page = position.list === list ? position.page : 1;
  const setPage = (next: number) => setPosition({ list, page: next });
  const [deleted, setDeleted] = useState<PersonRow>();

  const people = useQuery({
    queryKey: ['people', role, search, page],
    queryFn: () => api.people({ role: role === 'All' ? undefined : role, search, page }),
    placeholderData: keepPreviousData,
  });
  const closeAdd = () => setParams(role === 'All' ? {} : { role }, { replace: true });

  return (
    <>
      <PageHeader title={t('People')} text={t('Everyone who can log in to the app')}>
        <button className="button" onClick={() => setParams(role === 'All' ? { add: '' } : { role, add: '' })}>
          <Icon name="add" size={18} />{t('Add person')}
        </button>
      </PageHeader>
      <div className="toolbar">
        <Chips
          label={t('Role')}
          options={filters.map(({ value, label }) => ({ value, label: t(label) }))}
          value={role}
          onChange={(value) => setParams(value === 'All' ? {} : { role: value })}
        />
        <div className="search">
          <Icon name="search" />
          <input
            type="search"
            aria-label={t('Search by name or username')}
            placeholder={t('Search by name or username')}
            value={text}
            onChange={(event) => setText(event.target.value)}
          />
        </div>
      </div>
      <Loaded queries={[people]}>
        {() => {
          const { items, totalCount, pageSize } = people.data!;
          if (totalCount === 0) {
            return <p className="subtitle" role="status">{search ? t('Nobody found for “{search}”.', { search }) : t('Nobody here yet.')}</p>;
          }
          return (
            <>
              <div className="table">
                <table aria-label={t('People')}>
                  <thead>
                    <tr>
                      <th style={{ width: '30%' }}>{t('Name')}</th>
                      <th style={{ width: '18%' }}>{t('Username')}</th>
                      <th style={{ width: '16%' }}>{t('Role')}</th>
                      <th style={{ width: '20%' }}>{t('Class or subject')}</th>
                      <th style={{ width: '16%' }} className="end">{t('Actions')}</th>
                    </tr>
                  </thead>
                  <tbody>
                    {items.map((person) => (
                      <tr key={person.id}>
                        <th scope="row"><PersonCell person={person} to={`/people/${person.id}`} /></th>
                        <td className="muted">{person.username}</td>
                        <td><Tag color={roleColors[person.role]}>{t(person.role)}</Tag></td>
                        <td><Belonging person={person} /></td>
                        <td className="end">
                          <span className="icon-buttons">
                            <IconButton icon="edit" green label={t('Edit {name}', { name: person.fullName })} onClick={() => navigate(`/people/${person.id}`)} />
                            {/* An admin who deletes their own account could lock the school out. */}
                            {person.username !== session.username && (
                              <IconButton icon="trash" label={t('Delete {name}', { name: person.fullName })} onClick={() => setDeleted(person)} />
                            )}
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              <div className="toolbar">
                <span className="text" role="status">
                  {items.length === 0
                    ? t('Nobody on this page')
                    : plural(totalCount, '{from} to {to} of {count} person', '{from} to {to} of {count} people', {
                      from: (page - 1) * pageSize + 1,
                      to: (page - 1) * pageSize + items.length,
                    })}
                </span>
                <div className="chips">
                  <button className="button grey" disabled={page === 1} onClick={() => setPage(page - 1)}>{t('Previous')}</button>
                  <button className="button grey" disabled={page * pageSize >= totalCount} onClick={() => setPage(page + 1)}>{t('Next')}</button>
                </div>
              </div>
            </>
          );
        }}
      </Loaded>
      {params.has('add') && <AddPerson onClose={closeAdd} />}
      {deleted && <DeletePerson person={deleted} onClose={() => setDeleted(undefined)} />}
    </>
  );
}

function Belonging({ person }: { person: PersonRow }) {
  if (person.role === 'Student') return person.classes.join(', ') || <span className="warning">{t('No class')}</span>;
  if (person.role === 'Teacher') return person.subjects.join(', ') || <span className="warning">{t('No subject')}</span>;
  if (person.role === 'Parent') {
    return person.childrenCount > 0
      ? plural(person.childrenCount, '{count} child', '{count} children')
      : <span className="warning">{t('No child linked')}</span>;
  }
  return <span className="muted">–</span>;
}

export function DeletePerson({ person, onClose, onDeleted }: {
  person: { id: string; fullName: string };
  onClose: () => void;
  onDeleted?: () => void;
}) {
  return (
    <ConfirmDialog
      title={t('Delete {name}?', { name: person.fullName })}
      text={t('They will no longer be able to log in. You cannot undo this.')}
      keep={t('Keep account')}
      action={t('Delete account')}
      onConfirm={() => api.deletePerson(person.id)}
      onClose={onClose}
      onDone={onDeleted}
    />
  );
}

const roles: { value: Role; text: Text }[] = [
  { value: 'Student', text: 'Homework and grades' },
  { value: 'Teacher', text: 'Classes and grading' },
  { value: 'Parent', text: 'Follows a child' },
  { value: 'Admin', text: 'Manages the school' },
];

function AddPerson({ onClose }: { onClose: () => void }) {
  const navigate = useNavigate();
  const classes = useQuery({ queryKey: ['classes'], queryFn: api.classes });
  const [role, setRole] = useState<Role>('Student');
  const [fullName, setFullName] = useState('');
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [classId, setClassId] = useState('');
  // Kept when the account was added but the class was not, so trying again does not add it twice.
  const addedId = useRef<string>(undefined);

  const add = useChange(
    async () => {
      addedId.current ??= await api.addPerson({ username: username.trim(), password, fullName: fullName.trim(), role });
      if (role === 'Student' && classId) await api.enroll(addedId.current, classId);
      return addedId.current;
    },
    (id) => {
      // A parent still needs a child, and that is done on their page.
      if (role === 'Parent') navigate(`/people/${id}`);
      else onClose();
    },
  );

  return (
    <FormDialog
      title={t('Add person')}
      text={t('They log in with this username and password.')}
      width={600}
      action={t('Add person')}
      isBusy={add.isPending}
      error={add.error}
      onSubmit={() => add.mutate()}
      onClose={onClose}
    >
      <fieldset>
        <legend>{t('Role')}</legend>
        <div className="row">
          {roles.map((option) => (
            <label key={option.value} className="role">
              <input type="radio" name="role" checked={role === option.value} onChange={() => setRole(option.value)} />
              <span>
                <strong>{t(option.value)}</strong>
                <span className="small">{t(option.text)}</span>
              </span>
            </label>
          ))}
        </div>
      </fieldset>
      <TextField label={t('Full name')} icon="person" required maxLength={100} value={fullName} onChange={(e) => setFullName(e.target.value)} />
      <div className="fields">
        <TextField
          label={t('Username')} required maxLength={50} autoComplete="off" autoCapitalize="none"
          value={username} onChange={(e) => setUsername(e.target.value)}
        />
        <TextField
          label={t('Password')} icon="lock" type="password" hint={t('At least {count} characters', { count: minPassword(role) })} required minLength={minPassword(role)}
          autoComplete="new-password" value={password} onChange={(e) => setPassword(e.target.value)}
        />
      </div>
      {role === 'Student' && (
        <SelectField label={t('Class')} hint={t('You can change it later.')} value={classId} onChange={(e) => setClassId(e.target.value)}>
          <option value="">{t('No class yet')}</option>
          {classes.data?.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
        </SelectField>
      )}
    </FormDialog>
  );
}
