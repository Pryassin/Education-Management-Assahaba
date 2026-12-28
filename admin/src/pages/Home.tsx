import { useQuery } from '@tanstack/react-query';
import { Link } from 'react-router';
import { api } from '../api';
import banner from '../assets/banner.jpg';
import classesImage from '../assets/tile_classes.png';
import peopleImage from '../assets/tile_people.png';
import scheduleImage from '../assets/tile_schedule.png';
import { Icon } from '../components/Icon';
import { Loaded, PageHeader, SectionTitle } from '../components/ui';
import { count, dayNames, list, timeRange } from '../format';

export function Home() {
  const dashboard = useQuery({ queryKey: ['dashboard'], queryFn: api.dashboard });
  const lessons = useQuery({ queryKey: ['lessons'], queryFn: api.lessons });
  const today = new Date();

  return (
    <>
      <PageHeader
        title="Home"
        text={today.toLocaleDateString('en-US', { weekday: 'long', month: 'long', day: 'numeric' })}
      >
        <Link to="/news/new" className="button outline"><Icon name="news" size={18} />Post news</Link>
        <Link to="/people?add" className="button"><Icon name="add" size={18} />Add person</Link>
      </PageHeader>
      <Loaded queries={[dashboard, lessons]}>
        {() => {
          const school = dashboard.data!;
          const requests = school.deletionRequests;
          const people = school.students + school.teachers + school.parents + school.admins;
          const days = [...new Set(lessons.data!.map((lesson) => lesson.day))].sort();
          const todaysLessons = lessons.data!.filter((lesson) => lesson.day === today.getDay());
          const { studentsWithoutClass, parentsWithoutChildren, groupsWithoutTeacher } = school;
          const names = studentsWithoutClass.map((student) => student.fullName);
          const isAllSet = studentsWithoutClass.length + parentsWithoutChildren.length + groupsWithoutTeacher.length === 0;

          return (
            <>
              <section className="banner">
                <img src={banner} alt="" />
                <div>
                  <h2>
                    {requests === 0 ? 'No ' : `${requests} `}
                    <span className="green-text">account {requests === 1 ? 'request' : 'requests'}</span> to answer
                  </h2>
                  <p className="subtitle">
                    {requests === 0
                      ? 'When someone asks to delete their account, you answer it here.'
                      : `${requests === 1 ? 'One person' : `${requests} people`} asked to delete their account.`}
                  </p>
                  {requests > 0 && <Link to="/requests" className="button">Check now</Link>}
                </div>
              </section>

              <div className="tiles">
                <Link to="/people" className="tile blue">
                  <img src={peopleImage} alt="" />
                  <strong>{count(people, 'person', 'people')}</strong>
                  <span>
                    {[
                      count(school.students, 'student'),
                      count(school.teachers, 'teacher'),
                      count(school.parents, 'parent'),
                      count(school.admins, 'admin'),
                    ].join(', ')}
                  </span>
                </Link>
                <Link to="/classes" className="tile purple">
                  <img src={classesImage} alt="" />
                  <strong>{count(school.classes, 'class', 'classes')}</strong>
                  <span>{count(school.subjects, 'subject')} taught by {count(school.teachers, 'teacher')}</span>
                </Link>
                <Link to="/schedule" className="tile green">
                  <img src={scheduleImage} alt="" />
                  <strong>{count(school.lessons, 'lesson')} a week</strong>
                  <span>
                    {days.length === 0
                      ? 'Add the first lesson'
                      : days.length === 1 ? dayNames[days[0]] : `${dayNames[days[0]]} to ${dayNames[days.at(-1)!]}`}
                  </span>
                </Link>
              </div>

              <div className="columns">
                <section className="card tinted">
                  <SectionTitle title="Today's lessons">
                    <Link to="/schedule" className="link">See the week</Link>
                  </SectionTitle>
                  {todaysLessons.length === 0 && <p className="text">There are no lessons today.</p>}
                  <div>
                    {todaysLessons.map((lesson) => (
                      <div key={lesson.id} className="lesson-row">
                        <span className="when">{timeRange(lesson)}</span>
                        <span className="stack-2">
                          <span className="name">{lesson.subjectName}, {lesson.className}</span>
                          <span className="small">{lesson.teacherName}</span>
                        </span>
                      </div>
                    ))}
                  </div>
                </section>

                <section className="card">
                  <SectionTitle title="Needs your attention" />
                  {isAllSet && <p className="text">Everything is set up.</p>}
                  <div>
                    {studentsWithoutClass.length > 0 && (
                      <Attention
                        title={`${count(names.length, 'student has', 'students have')} no class`}
                        text={names.length > 3 ? `${names.slice(0, 2).join(', ')} and ${names.length - 2} more` : list(names)}
                        to="/classes"
                        action="Add to a class"
                      />
                    )}
                    {groupsWithoutTeacher.map((group) => (
                      <Attention
                        key={group.allocationId}
                        title={`${group.className} has no ${group.subjectName} teacher`}
                        text={`Its students have no ${group.subjectName} lessons`}
                        to={`/classes/${group.classId}`}
                        action="Choose a teacher"
                      />
                    ))}
                    {parentsWithoutChildren.length > 0 && (
                      <Attention
                        title={`${count(parentsWithoutChildren.length, 'parent has', 'parents have')} no child linked`}
                        text="They see an empty app until you link one"
                        to={parentsWithoutChildren.length === 1 ? `/people/${parentsWithoutChildren[0].id}` : '/people?role=Parent'}
                        action="Link children"
                      />
                    )}
                  </div>
                </section>
              </div>
            </>
          );
        }}
      </Loaded>
    </>
  );
}

function Attention({ title, text, to, action }: { title: string; text: string; to: string; action: string }) {
  return (
    <div className="attention">
      <span className="stack-2">
        <span className="name">{title}</span>
        <span className="small">{text}</span>
      </span>
      <Link to={to} className="link">{action}</Link>
    </div>
  );
}
