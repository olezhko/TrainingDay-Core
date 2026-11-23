import { MarkType } from 'prosemirror-model';
import { EditorState, Transaction } from 'prosemirror-state';
import { EditorView } from 'prosemirror-view';
import { ToolbarCustomMenuItem } from 'ngx-editor';
import { FONT_FAMILIES, FONT_SIZES } from './blog-editor-schema';

/* Toolbar items for the blog editors. They need blogEditorSchema (font_size / font_family marks). */

/** Sets (or with `attrs = null` removes) a mark on the selection; with a bare cursor it applies to what is typed next. */
function setMark(state: EditorState, type: MarkType, attrs: Record<string, unknown> | null): Transaction {
  const { tr, selection } = state;
  if (selection.empty) {
    tr.removeStoredMark(type);
    if (attrs) tr.addStoredMark(type.create(attrs));
    return tr;
  }
  for (const { $from, $to } of selection.ranges) {
    tr.removeMark($from.pos, $to.pos, type);
    if (attrs) tr.addMark($from.pos, $to.pos, type.create(attrs));
  }
  return tr.scrollIntoView();
}

/** The mark's attribute at the cursor / selection start, or '' if not set. */
function currentValue(state: EditorState, type: MarkType, attr: string): string {
  const { selection, storedMarks } = state;
  const markSet = storedMarks ?? (selection.empty ? selection.$from.marks() : selection.$from.marksAcross(selection.$to) ?? []);
  return String(type.isInSet(markSet)?.attrs[attr] ?? '');
}

function selectMenu(
  markName: string,
  attr: string,
  title: string,
  options: { value: string; label: string }[],
): ToolbarCustomMenuItem {
  return (view: EditorView) => {
    const type = view.state.schema.marks[markName];
    const dom = document.createElement('div');
    dom.className = 'NgxEditor__MenuItem td-editor-select';

    const select = document.createElement('select');
    select.title = title;
    select.setAttribute('aria-label', title);
    for (const option of [{ value: '', label: title }, ...options]) {
      select.add(new Option(option.label, option.value));
    }
    select.addEventListener('change', () => {
      const value = select.value;
      view.dispatch(setMark(view.state, type, value ? { [attr]: value } : null));
      view.focus();
    });
    dom.appendChild(select);

    const update = (state: EditorState) => {
      select.value = currentValue(state, type, attr);
    };
    update(view.state);
    return { dom, update };
  };
}

export const fontSizeMenu = selectMenu(
  'font_size', 'size', 'Size',
  FONT_SIZES.map(size => ({ value: String(size), label: `${size}px` })));

export const fontFamilyMenu = selectMenu(
  'font_family', 'family', 'Font',
  FONT_FAMILIES.map(f => ({ value: f.id, label: f.label })));

/**
 * Clears all formatting in the selection: every mark except links, and headings / alignment / indentation
 * on the selected paragraphs. Lists, tables, images and blockquotes are kept.
 */
export const clearFormattingMenu: ToolbarCustomMenuItem = (view: EditorView) => {
  const dom = document.createElement('div');
  dom.className = 'NgxEditor__MenuItem td-table-menu';
  const button = document.createElement('button');
  button.type = 'button';
  button.className = 'td-table-menu__btn';
  button.textContent = 'T✕ Clear';
  button.title = 'Clear all formatting';
  button.addEventListener('mousedown', e => {
    e.preventDefault();
    const { state } = view;
    const { schema, selection } = state;
    const tr = state.tr;

    if (selection.empty) {
      tr.setStoredMarks([]);
    } else {
      for (const { $from, $to } of selection.ranges) {
        for (const type of Object.values(schema.marks)) {
          if (type.name !== 'link') tr.removeMark($from.pos, $to.pos, type);
        }
      }
    }

    const paragraph = schema.nodes['paragraph'];
    const { from, to } = selection;
    state.doc.nodesBetween(from, to, (node, pos) => {
      if (!node.isTextblock) return true;
      if (node.type === schema.nodes['heading']) {
        tr.setNodeMarkup(pos, paragraph);
      } else if (node.type === paragraph && (node.attrs['align'] || node.attrs['indent'])) {
        tr.setNodeMarkup(pos, paragraph, { ...node.attrs, align: null, indent: null });
      }
      return false;
    });

    view.dispatch(tr);
    view.focus();
  });
  dom.appendChild(button);
  return { dom, update: () => {} };
};
