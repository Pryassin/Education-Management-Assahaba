import { useMutation, useQuery } from '@tanstack/react-query';
import { useRef, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router';
import { api, type News } from '../api';
import logo from '../assets/logo.svg';
import { Icon } from '../components/Icon';
import { ErrorText, FileImage, Loaded, PageHeader, submit, TextArea, TextField, useChange } from '../components/ui';

const back = { to: '/news', label: 'News' };
const maxPhotoSize = 10 * 1024 * 1024;

export function NewsForm() {
  const { id } = useParams();
  const news = useQuery({ queryKey: ['news'], queryFn: api.news, enabled: id !== undefined });
  if (!id) return <Editor />;
  const item = news.data?.find((other) => other.id === id);
  if (item) return <Editor key={item.id} item={item} />;
  return (
    <>
      <PageHeader title={news.data ? 'News not found' : 'Edit news'} back={back} />
      <Loaded queries={[news]}>{() => <p className="subtitle">It may have been deleted.</p>}</Loaded>
    </>
  );
}

function Editor({ item }: { item?: News }) {
  const navigate = useNavigate();
  const [title, setTitle] = useState(item?.title ?? '');
  const [content, setContent] = useState(item?.content ?? '');
  const [imageId, setImageId] = useState(item?.imageId ?? null);
  const [isDragging, setIsDragging] = useState(false);
  const fileInput = useRef<HTMLInputElement>(null);

  const upload = useMutation({
    mutationFn: async (file: File) => {
      if (!['image/jpeg', 'image/png'].includes(file.type)) throw new Error('Choose a JPG or PNG photo.');
      if (file.size > maxPhotoSize) throw new Error('The photo is larger than 10 MB. Choose a smaller one.');
      return api.uploadFile(file);
    },
    onSuccess: setImageId,
  });
  const save = useChange(
    async () => {
      const news = { title: title.trim(), content: content.trim(), imageId };
      await (item ? api.updateNews(item.id, news) : api.addNews(news));
    },
    () => navigate('/news'),
  );
  const paragraphs = content.split(/\n\s*\n/).map((text) => text.trim()).filter(Boolean);

  return (
    <form className="form-page" onSubmit={submit(() => save.mutate())}>
      <PageHeader title={item ? 'Edit news' : 'Post news'} text="Everyone in the school will see it" back={back}>
        <Link to="/news" className="button grey">Cancel</Link>
        <button className="button" disabled={save.isPending || upload.isPending}>{item ? 'Save changes' : 'Post'}</button>
      </PageHeader>
      <ErrorText error={save.error} />
      <div className="news-form">
        <div className="news-fields">
          <TextField label="Title" required maxLength={200} value={title} onChange={(e) => setTitle(e.target.value)} />
          <TextArea label="Text" required maxLength={20000} rows={9} value={content} onChange={(e) => setContent(e.target.value)} />
          <div className="field">
            <span className="label">Photo</span>
            <button
              type="button"
              className={`drop${isDragging ? ' dragging' : ''}`}
              disabled={upload.isPending}
              onClick={() => fileInput.current!.click()}
              onDragOver={(event) => { event.preventDefault(); setIsDragging(true); }}
              onDragLeave={() => setIsDragging(false)}
              onDrop={(event) => {
                event.preventDefault();
                setIsDragging(false);
                const file = event.dataTransfer.files[0];
                if (file) upload.mutate(file);
              }}
            >
              <Icon name="image" size={28} />
              {upload.isPending ? <span>Uploading…</span> : (
                <span>
                  {imageId ? 'Drop another photo here, or ' : 'Drop a photo here, or '}
                  <span className="green-text">choose a file</span>
                </span>
              )}
            </button>
            <input
              ref={fileInput} type="file" accept="image/jpeg,image/png" hidden aria-label="Photo"
              onChange={(event) => {
                const file = event.target.files?.[0];
                if (file) upload.mutate(file);
                // The same file can be chosen again.
                event.target.value = '';
              }}
            />
            <ErrorText error={upload.error} />
            {imageId && (
              <div><button type="button" className="button grey" onClick={() => setImageId(null)}>Remove photo</button></div>
            )}
          </div>
        </div>
        <div className="preview">
          <span className="label">How it looks in the app</span>
          <div className="phone">
            <div className="phone-brand"><img src={logo} alt="" /><span>THE COMPANIONS SCHOOL</span></div>
            {imageId && <FileImage id={imageId} alt="" className="phone-photo" />}
            <strong>{title || 'Title'}</strong>
            {paragraphs.length > 0
              ? paragraphs.map((text, index) => <p key={index} className="text">{text}</p>)
              : <p className="text">Your text</p>}
          </div>
        </div>
      </div>
    </form>
  );
}
