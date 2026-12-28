import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { Link } from 'react-router';
import { api, type Person } from '../api';
import { AddToClass } from '../components/AddToClass';
import { Icon } from '../components/Icon';
import {
  FormDialog, Loaded, PageHeader, PersonCell, SectionTitle, SubjectTag, TextField, useChange,
} from '../components/ui';
import { count } from '../format';

export function Classes() {
  const classes = useQuery({ queryKey: ['classes'], queryFn: api.classes });
  const groups = useQuery({ queryKey: ['groups'], queryFn: api.groups });
  const enrollments = useQuery({ queryKey: ['enrollments'], queryFn: api.enrollments });
  const dashboard = useQuery({ queryKey: ['dashboard'], queryFn: api.dashboard });
  const [isAdding, setIsAdding] = useState(false);
  const [student, setStudent] = useState<Person>();
  const studentCount = new Set(enrollments.data?.map((enrollment) => enrollment.studentId)).size;

  return (
    <>
      <PageHeader
        title="Classes"
        text={classes.data && enrollments.data &&
          `${count(classes.data.length, 'class', 'classes')} with ${count(studentCount, 'student')}`}
      >
        <button className="button" onClick={() => setIsAdding(true)}><Icon name="add" size={18} />Add class</button>
      </PageHeader>
      <Loaded queries={[classes, groups, enrollments, dashboard]}>
        {() => (
          <>
            {classes.data!.length === 0 && <p className="subtitle">There are no classes yet. Add the first one.</p>}
            <div className="class-grid">
              {classes.data!.map((item) => {
                const subjects = [...new Set(groups.data!.filter((g) => g.classId === item.id).map((g) => g.subjectName))];
                const missing = dashboard.data!.groupsWithoutTeacher.filter((g) => g.classId === item.id);
                return (
                  <Link key={item.id} to={`/classes/${item.id}`} className="card tinted class-card">
                    <span className="class-name"><strong>{item.name}</strong><Icon name="next" /></span>
                    <span className="subtitle">
                      {count(enrollments.data!.filter((e) => e.classId === item.id).length, 'student')}
                    </span>
                    {subjects.length > 0 && (
                      <span className="chips">{subjects.map((name) => <SubjectTag key={name} name={name} />)}</span>
                    )}
                    {missing.map((g) => <span key={g.allocationId} className="warning">No {g.subjectName} teacher yet</span>)}
                    {subjects.length + missing.length === 0 && <span className="warning">No subject yet</span>}
                  </Link>
                );
              })}
            </div>
            {dashboard.data!.studentsWithoutClass.length > 0 && (
              <section className="card">
                <SectionTitle title="Students without a class" />
                <p className="text">They see no lessons or homework until you add them to a class.</p>
                <div>
                  {dashboard.data!.studentsWithoutClass.map((person) => (
                    <div key={person.id} className="person-row">
                      <PersonCell person={person} showUsername to={`/people/${person.id}`} />
                      <button className="button outline" aria-label={`Add ${person.fullName} to a class`} onClick={() => setStudent(person)}>
                        Add to a class
                      </button>
                    </div>
                  ))}
                </div>
              </section>
            )}
          </>
        )}
      </Loaded>
      {isAdding && <ClassName onClose={() => setIsAdding(false)} />}
      {student && <AddToClass student={student} onClose={() => setStudent(undefined)} />}
    </>
  );
}

/** Adds a class, or renames the given one. */
export function ClassName({ schoolClass, onClose }: { schoolClass?: { id: string; name: string }; onClose: () => void }) {
  const [name, setName] = useState(schoolClass?.name ?? '');
  const save = useChange(
    async () => { await (schoolClass ? api.renameClass(schoolClass.id, name.trim()) : api.addClass(name.trim())); },
    onClose,
  );
  return (
    <FormDialog
      title={schoolClass ? `Rename ${schoolClass.name}` : 'Add class'}
      text={schoolClass ? undefined : 'You can add its subjects and students next.'}
      width={480}
      action={schoolClass ? 'Rename' : 'Add class'}
      isBusy={save.isPending}
      canSubmit={name.trim() !== ''}
      error={save.error}
      onSubmit={() => save.mutate()}
      onClose={onClose}
    >
      <TextField label="Name" required placeholder="For example, Class E" value={name} onChange={(e) => setName(e.target.value)} />
    </FormDialog>
  );
}
