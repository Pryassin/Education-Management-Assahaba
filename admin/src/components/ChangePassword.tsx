import { useMutation } from '@tanstack/react-query';
import { useState } from 'react';
import { api } from '../api';
import { t } from '../settings';
import { Dialog, FormDialog, TextField } from './ui';

/** Changes the password of the admin who is logged in. */
export function ChangePassword({ onClose }: { onClose: () => void }) {
  const [current, setCurrent] = useState('');
  const [password, setPassword] = useState('');
  const save = useMutation({ mutationFn: () => api.changePassword(current, password) });

  if (save.isSuccess) {
    return (
      <Dialog title={t('Change password')} width={480} onClose={onClose}>
        <p className="success" role="status">{t('Your password was changed.')}</p>
        <div className="actions"><button type="button" className="button" onClick={onClose}>{t('Close')}</button></div>
      </Dialog>
    );
  }
  return (
    <FormDialog
      title={t('Change password')}
      text={t('You use the new password the next time you log in.')}
      width={480}
      action={t('Save')}
      isBusy={save.isPending}
      error={save.error}
      onSubmit={() => save.mutate()}
      onClose={onClose}
    >
      <TextField
        label={t('Current password')} icon="lock" type="password" required autoComplete="current-password"
        value={current} onChange={(event) => setCurrent(event.target.value)}
      />
      <TextField
        label={t('New password')} icon="lock" type="password" hint={t('At least 6 characters')} required minLength={6}
        autoComplete="new-password" value={password} onChange={(event) => setPassword(event.target.value)}
      />
    </FormDialog>
  );
}
