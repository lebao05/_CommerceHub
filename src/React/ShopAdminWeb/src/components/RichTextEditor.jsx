import { CKEditor } from '@ckeditor/ckeditor5-react';
import { BlockQuote, Bold, ClassicEditor, Essentials, Heading, Italic, Link, List, Paragraph, Underline } from 'ckeditor5';
import 'ckeditor5/ckeditor5.css';

const editorConfig = {
  licenseKey: 'GPL',
  plugins: [Essentials, Heading, Paragraph, Bold, Italic, Underline, Link, List, BlockQuote],
  toolbar: [
    'undo', 'redo', '|', 'heading', '|', 'bold', 'italic', 'underline', '|',
    'link', 'bulletedList', 'numberedList', '|', 'blockQuote',
  ],
  heading: {
    options: [
      { model: 'paragraph', title: 'Paragraph', class: 'ck-heading_paragraph' },
      { model: 'heading2', view: 'h2', title: 'Heading 2', class: 'ck-heading_heading2' },
      { model: 'heading3', view: 'h3', title: 'Heading 3', class: 'ck-heading_heading3' },
    ],
  },
  link: { addTargetToExternalLinks: true, defaultProtocol: 'https://' },
};

export default function RichTextEditor({ value, onChange, disabled = false, label = 'Description' }) {
  return (
    <div className="field rich-text-field">
      <span>{label}</span>
      <CKEditor
        editor={ClassicEditor}
        config={editorConfig}
        data={value}
        disabled={disabled}
        onChange={(_, editor) => onChange(editor.getData())}
      />
      <span className="field-hint">Use the toolbar to format the product description.</span>
    </div>
  );
}
