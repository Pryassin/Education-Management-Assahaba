import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { api } from '../api';
import { FormDialog, SelectField, useChange } from './ui';

export function AddToClass({ student, joined = [], onClose }: {
  student: { id: string; fullName: string };
  /** IDs of the classes the student is already in. */
  joined?: string[];
  onClose: () => void;
}) {
  const classes = useQuery({ queryKey: ['classes'], queryFn: api.classes });
  const [classId, setClassId] = useState('');
  const add = useChange(() => api.enroll(student.id, classId), onClose);
  const others = classes.data?.filter((item) => !joined.includes(item.id)) ?? [];
  return (
    <FormDialog
      title="Add to a class"
      text={`${student.fullName} will see its lessons and homework.`}
      width={480}
      action="Add to class"
      isBusy={add.isPending}
      error={add.error ?? classes.error}
      onSubmit={() => add.mutate()}
      onClose={onClose}
    >
      <SelectField
        label="Class" required value={classId} onChange={(e) => setClassId(e.target.value)}
        hint={classes.data && others.length === 0 ? 'There is no other class. Add one on the Classes page.' : undefined}
      >
        <option value="">Choose a class</option>
        {others.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
      </SelectField>
    </FormDialog>
  );
}
