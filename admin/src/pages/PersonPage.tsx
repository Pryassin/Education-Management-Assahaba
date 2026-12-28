import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router';
import { api, type Person, type PersonDetails, type Session } from '../api';
import { AddToClass } from '../components/AddToClass';
import { Icon } from '../components/Icon';
import { PersonPicker } from '../components/PersonPicker';
import {
  Avatar, ConfirmDialog, ErrorText, FormDialog, IconButton, Loaded, PageHeader, PersonCell, SectionTitle, SubjectTag, submit,
  Tag, TextField, useChange,
} from '../components/ui';
import { classList, count, list } from '../format';
import { DeletePerson, roleColors } from './People';

const back = { to: '/people', label: 'People' };

export function PersonPage({ session }: { session: Session }) {
  const { id = '' } = useParams();
  const navigate = useNavigate();
  const person = useQuery({ queryKey: ['person', id], queryFn: () => api.person(id) });
  const [isDeleting, setIsDeleting] = useState(false);
  const data = person.data;

  return (
    <>
      <PageHeader title={data?.fullName ?? 'Person'} text={data && describe(data)} back={back}>
        {data && data.username !== session.username && (
          <button className="button danger-outline" onClick={() => setIsDeleting(true)}>
            <Icon name="trash" size={18} />Delete account
          </button>
        )}
      </PageHeader>
      <Loaded queries={[person]}>
        {() => (
          <div className="details">
            <AccountForm key={data!.id} person={data!} />
            <div className="details-main">
              {data!.role === 'Student' && <StudentClasses student={data!} />}
              {data!.role === 'Student' && <StudentParents student={data!} />}
              {data!.role === 'Parent' && <Children parent={data!} />}
              {data!.role === 'Teacher' && <TeacherGroups teacher={data!} />}
              <SectionTitle title="Contact details" />
              <section className="card">
                {[['Email', data!.email], ['Phone', data!.phoneNumber], ['Address', data!.address]].map(([label, value]) => (
                  <div key={label} className="contact">
                    <span className="muted">{label}</span>
                    <span>{value ?? <span className="muted">Not added</span>}</span>
                  </div>
                ))}
              </section>
            </div>
          </div>
        )}
      </Loaded>
      {isDeleting && data && (
        <DeletePerson person={data} onClose={() => setIsDeleting(false)} onDeleted={() => navigate('/people')} />
      )}
    </>
  );
}

function describe(person: PersonDetails): string {
  switch (person.role) {
    case 'Student':
      return person.classes.length > 0 ? `Student in ${list(person.classes.map((c) => c.className))}` : 'Student without a class';
    case 'Teacher':
      return person.groups.length > 0 ? `Teaches ${list([...new Set(person.groups.map((g) => g.subjectName))])}` : 'Teacher without a subject';
    case 'Parent':
      return person.children.length > 0 ? `Parent of ${count(person.children.length, 'student')}` : 'Parent without a child linked';
    default:
      return 'Manages the school';
  }
}

function AccountForm({ person }: { person: PersonDetails }) {
  const [fullName, setFullName] = useState(person.fullName);
  const [password, setPassword] = useState('');
  const save = useChange(() => api.updatePerson(person.id, fullName.trim(), password), () => setPassword(''));
  const edit = (change: () => void) => {
    change();
    save.reset();
  };
  return (
    <form className="card tinted account-form" onSubmit={submit(() => save.mutate())}>
      <div className="account-photo">
        <Avatar name={person.fullName} size={96} />
        <strong>{person.fullName}</strong>
        <Tag color={roleColors[person.role]}>{person.role}</Tag>
      </div>
      <TextField label="Full name" required maxLength={100} value={fullName} onChange={(e) => edit(() => setFullName(e.target.value))} />
      <div className="stack-2">
        <strong className="label">Username</strong>
        <span className="subtitle">{person.username}</span>
      </div>
      <TextField
        label="New password" type="password" placeholder="Leave empty to keep it" hint="At least 6 characters"
        minLength={6} autoComplete="new-password" value={password} onChange={(e) => edit(() => setPassword(e.target.value))}
      />
      <ErrorText error={save.error} />
      {save.isSuccess && <p className="success" role="status">Changes saved.</p>}
      <button className="button" disabled={save.isPending}>Save changes</button>
    </form>
  );
}

function StudentClasses({ student }: { student: PersonDetails }) {
  const [isAdding, setIsAdding] = useState(false);
  const [removed, setRemoved] = useState<PersonDetails['classes'][number]>();
  return (
    <>
      <SectionTitle title="Classes">
        <button className="button outline" onClick={() => setIsAdding(true)}><Icon name="add" size={18} />Add to a class</button>
      </SectionTitle>
      {student.classes.length === 0 ? (
        <p className="warning">They see no lessons or homework until you add them to a class.</p>
      ) : (
        <div className="table">
          <table className="small-table" aria-label={`Classes of ${student.fullName}`}>
            <thead><tr><th>Class</th><th>Subjects</th><th className="end">Actions</th></tr></thead>
            <tbody>
              {student.classes.map((item) => (
                <tr key={item.enrollmentId}>
                  <th scope="row"><Link to={`/classes/${item.classId}`} className="link">{item.className}</Link></th>
                  <td>{item.subjects.join(', ') || <span className="muted">No subject yet</span>}</td>
                  <td className="end">
                    <span className="icon-buttons">
                      <IconButton icon="close" label={`Remove from ${item.className}`} onClick={() => setRemoved(item)} />
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {isAdding && <AddToClass student={student} joined={student.classes.map((c) => c.classId)} onClose={() => setIsAdding(false)} />}
      {removed && (
        <ConfirmDialog
          title={`Remove from ${removed.className}?`}
          text={`${student.fullName} will no longer see the lessons and homework of ${removed.className}. You can add them again.`}
          action="Remove"
          onConfirm={() => api.unenroll(removed.enrollmentId)}
          onClose={() => setRemoved(undefined)}
        />
      )}
    </>
  );
}

function StudentParents({ student }: { student: PersonDetails }) {
  const [isLinking, setIsLinking] = useState(false);
  const [unlinked, setUnlinked] = useState<Person>();
  const [selected, setSelected] = useState<Person[]>([]);
  const close = () => {
    setIsLinking(false);
    setSelected([]);
  };
  const link = useChange(() => api.linkChild(selected[0].id, student.id), close);
  return (
    <>
      <SectionTitle title="Parents">
        <button className="button outline" onClick={() => setIsLinking(true)}><Icon name="add" size={18} />Link a parent</button>
      </SectionTitle>
      {student.parents.length === 0 ? (
        <p className="text">No parent follows this student yet.</p>
      ) : (
        <div className="table">
          <table className="small-table" aria-label={`Parents of ${student.fullName}`}>
            <thead><tr><th>Name</th><th>Username</th><th className="end">Actions</th></tr></thead>
            <tbody>
              {student.parents.map((parent) => (
                <tr key={parent.id}>
                  <th scope="row"><PersonCell person={parent} to={`/people/${parent.id}`} /></th>
                  <td className="muted">{parent.username}</td>
                  <td className="end">
                    <span className="icon-buttons">
                      <IconButton icon="close" label={`Unlink ${parent.fullName}`} onClick={() => setUnlinked(parent)} />
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {isLinking && (
        <FormDialog
          title="Link a parent"
          text={`They will see the homework, grades and attendance of ${student.fullName}.`}
          action="Link parent"
          isBusy={link.isPending}
          canSubmit={selected.length > 0}
          error={link.error}
          onSubmit={() => link.mutate()}
          onClose={close}
        >
          <PersonPicker label="Parent" role="Parent" exclude={student.parents.map((p) => p.id)} selected={selected} onChange={setSelected} />
        </FormDialog>
      )}
      {unlinked && <Unlink parent={unlinked} student={student} onClose={() => setUnlinked(undefined)} />}
    </>
  );
}

function Unlink({ parent, student, onClose }: { parent: Person; student: Person; onClose: () => void }) {
  return (
    <ConfirmDialog
      title={`Unlink ${parent.fullName} and ${student.fullName}?`}
      text={`${parent.fullName} will no longer see this student’s homework, grades and attendance. You can link them again.`}
      action="Unlink"
      onConfirm={() => api.unlinkChild(parent.id, student.id)}
      onClose={onClose}
    />
  );
}

function Children({ parent }: { parent: PersonDetails }) {
  const [unlinked, setUnlinked] = useState<Person>();
  const [selected, setSelected] = useState<Person[]>([]);
  // A new key empties the search after a child was linked.
  const [linked, setLinked] = useState(0);
  const link = useChange(() => api.linkChild(parent.id, selected[0].id), () => {
    setSelected([]);
    setLinked(linked + 1);
  });
  const hasChildren = parent.children.length > 0;
  return (
    <>
      <SectionTitle title="Children" />
      {hasChildren ? (
        <div className="table">
          <table className="small-table" aria-label={`Children of ${parent.fullName}`}>
            <thead><tr><th>Name</th><th>Class</th><th className="end">Actions</th></tr></thead>
            <tbody>
              {parent.children.map((child) => (
                <tr key={child.id}>
                  <th scope="row"><PersonCell person={child} showUsername to={`/people/${child.id}`} /></th>
                  <td>{child.classes.join(', ') || <span className="warning">No class</span>}</td>
                  <td className="end">
                    <span className="icon-buttons">
                      <IconButton icon="close" label={`Unlink ${child.fullName}`} onClick={() => setUnlinked(child)} />
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : (
        <p className="warning">They see an empty app until you link a child.</p>
      )}
      <form className="card tinted" onSubmit={submit(() => link.mutate())}>
        <SectionTitle title={hasChildren ? 'Link another child' : 'Link a child'} />
        <p className="text">{parent.fullName} will see this student’s homework, grades and attendance.</p>
        <PersonPicker
          key={linked} label="Student" role="Student" exclude={parent.children.map((c) => c.id)}
          selected={selected} onChange={setSelected}
        />
        <ErrorText error={link.error} />
        <div><button className="button" disabled={selected.length === 0 || link.isPending}>Link child</button></div>
      </form>
      {unlinked && <Unlink parent={parent} student={unlinked} onClose={() => setUnlinked(undefined)} />}
    </>
  );
}

function TeacherGroups({ teacher }: { teacher: PersonDetails }) {
  const subjects = [...new Set(teacher.groups.map((group) => group.subjectName))];
  return (
    <>
      <SectionTitle title="Subjects and classes" />
      {subjects.length === 0 ? (
        <p className="warning">They have no class yet. Open a class to give them a subject.</p>
      ) : (
        <div className="table">
          <table className="small-table" aria-label={`Subjects of ${teacher.fullName}`}>
            <thead><tr><th>Subject</th><th>Classes</th></tr></thead>
            <tbody>
              {subjects.map((subject) => {
                const groups = teacher.groups.filter((group) => group.subjectName === subject);
                return (
                  <tr key={subject}>
                    <th scope="row"><SubjectTag name={subject} /></th>
                    <td>
                      {groups.length === 1
                        ? <Link to={`/classes/${groups[0].classId}`} className="link">{groups[0].className}</Link>
                        : classList(groups.map((group) => group.className))}
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}
