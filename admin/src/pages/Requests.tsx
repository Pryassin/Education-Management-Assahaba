import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { api, type DeletionRequest } from '../api';
import { Icon } from '../components/Icon';
import { ConfirmDialog, ErrorText, Loaded, PageHeader, PersonCell, useChange } from '../components/ui';
import { count, date } from '../format';

export function Requests() {
  const requests = useQuery({ queryKey: ['requests'], queryFn: api.deletionRequests });
  const [deleted, setDeleted] = useState<DeletionRequest>();
  const keep = useChange((userId: string) => api.rejectDeletion(userId));
  const waiting = requests.data?.length ?? 0;
  return (
    <>
      <PageHeader
        title="Account requests"
        text={requests.data && (waiting === 0
          ? 'Nobody is waiting for an answer'
          : `${count(waiting, 'person', 'people')} asked to delete their account`)}
      />
      <Loaded queries={[requests]}>
        {() => (
          <>
            <ErrorText error={keep.error} />
            {waiting > 0 && (
              <div className="requests">
                {requests.data!.map((request) => (
                  <article key={request.userId}>
                    <div><PersonCell person={request} showUsername size={52} to={`/people/${request.userId}`} /></div>
                    <span className="text">Asked on {date(request.requestedAt)}</span>
                    <div className="row">
                      <button
                        className="button grey" aria-label={`Keep the account of ${request.fullName}`}
                        disabled={keep.isPending} onClick={() => keep.mutate(request.userId)}
                      >
                        Keep account
                      </button>
                      <button
                        className="button danger-outline" aria-label={`Delete the account of ${request.fullName}`}
                        onClick={() => setDeleted(request)}
                      >
                        <Icon name="trash" size={18} />Delete account
                      </button>
                    </div>
                  </article>
                ))}
              </div>
            )}
            <p className="text narrow">
              Deleting an account cannot be undone. If you keep it, the person can continue to log in as before.
            </p>
          </>
        )}
      </Loaded>
      {deleted && (
        <ConfirmDialog
          title={`Delete ${deleted.fullName}?`}
          text="They will no longer be able to log in. You cannot undo this."
          keep="Cancel"
          action="Delete account"
          onConfirm={() => api.acceptDeletion(deleted.userId)}
          onClose={() => setDeleted(undefined)}
        />
      )}
    </>
  );
}
