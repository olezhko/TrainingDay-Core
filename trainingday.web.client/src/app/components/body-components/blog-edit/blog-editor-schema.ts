import { MarkSpec, NodeSpec, Schema } from 'prosemirror-model';
import { tableNodes } from 'prosemirror-tables';
import { marks, nodes } from 'ngx-editor';

/*
 * Formatting (font size/family, colours, alignment, indentation) is saved as CSS classes (styles.css), not inline
 * styles: the public blog page renders post HTML through [innerHTML], and Angular's sanitizer removes `style`
 * attributes but keeps `class`.
 */

export const FONT_SIZES = [12, 14, 16, 18, 20, 24, 28, 32, 40];

export const FONT_FAMILIES = [
  { id: 'arial', label: 'Arial' },
  { id: 'georgia', label: 'Georgia' },
  { id: 'times', label: 'Times New Roman' },
  { id: 'verdana', label: 'Verdana' },
  { id: 'trebuchet', label: 'Trebuchet MS' },
  { id: 'courier', label: 'Courier New' },
];

const FONT_SIZE_PREFIX = 'td-fs-';
const FONT_FAMILY_PREFIX = 'td-ff-';

function classMark(attr: string, prefix: string, isValid: (value: string) => boolean): MarkSpec {
  return {
    attrs: { [attr]: {} },
    parseDOM: [{
      tag: 'span',
      getAttrs: dom => {
        const cls = Array.from((dom as HTMLElement).classList).find(c => c.startsWith(prefix));
        const value = cls?.slice(prefix.length);
        return value && isValid(value) ? { [attr]: value } : false;
      },
    }],
    toDOM: mark => ['span', { class: prefix + mark.attrs[attr] }, 0],
  };
}

export const font_size = classMark('size', FONT_SIZE_PREFIX, v => FONT_SIZES.includes(Number(v)));
export const font_family = classMark('family', FONT_FAMILY_PREFIX, v => FONT_FAMILIES.some(f => f.id === v));

/**
 * ngx-editor's colour picker palette (DEFAULT_COLOR_PRESETS). Each colour has a .td-c-<hex> / .td-bg-<hex> class
 * in styles.css — keep both lists in sync.
 */
export const COLOR_PRESETS = [
  '#b60205', '#d93f0b', '#fbca04', '#0e8a16', '#006b75', '#1d76db', '#0052cc', '#5319e7',
  '#e99695', '#f9d0c4', '#fef2c0', '#c2e0c6', '#bfdadc', '#c5def5', '#bfd4f2', '#d4c5f9',
];

/**
 * Text / background colour as a class for palette colours. Other colours (old posts, pasted text) keep the
 * inline style: they show in the editor but are stripped on the public page.
 */
function colorMark(attr: string, cssProperty: string, prefix: string): MarkSpec {
  return {
    attrs: { [attr]: { default: null } },
    parseDOM: [
      {
        tag: 'span',
        getAttrs: dom => {
          const cls = Array.from((dom as HTMLElement).classList).find(c => c.startsWith(prefix));
          const color = cls ? '#' + cls.slice(prefix.length) : null;
          return color && COLOR_PRESETS.includes(color) ? { [attr]: color } : false;
        },
      },
      { style: cssProperty, getAttrs: value => ({ [attr]: value }) },
    ],
    toDOM: mark => {
      const color = String(mark.attrs[attr] ?? '').toLowerCase();
      return COLOR_PRESETS.includes(color)
        ? ['span', { class: prefix + color.slice(1) }, 0]
        : ['span', { style: `${cssProperty}:${mark.attrs[attr]};` }, 0];
    },
  };
}

/*
 * Alignment and indentation of paragraphs, headings and quotes as classes (.td-align-*, .td-indent-N) instead of
 * ngx-editor's inline styles. Old posts with style="text-align…" / data-indent are still read.
 */
const ALIGNS = ['left', 'center', 'right', 'justify'];
const MAX_INDENT = 10; // ngx-editor's limit

function readBlockAttrs(dom: HTMLElement): { align: string | null; indent: number | null } {
  const classes = Array.from(dom.classList);
  const alignClass = classes.find(c => c.startsWith('td-align-'))?.slice('td-align-'.length);
  const indentClass = classes.find(c => c.startsWith('td-indent-'))?.slice('td-indent-'.length);

  const align = alignClass ?? (dom.getAttribute('align') || dom.style.textAlign || null);
  const indent = parseInt(indentClass ?? dom.getAttribute('data-indent') ?? '', 10) || null;
  return {
    align: align && ALIGNS.includes(align) ? align : null,
    indent: indent ? Math.min(indent, MAX_INDENT) : null,
  };
}

function blockClass(attrs: { align?: string | null; indent?: number | null }): { class?: string } {
  const classes = [];
  if (attrs.align && attrs.align !== 'left') classes.push(`td-align-${attrs.align}`);
  if (attrs.indent) classes.push(`td-indent-${attrs.indent}`);
  return classes.length ? { class: classes.join(' ') } : {};
}

const paragraph: NodeSpec = {
  ...nodes['paragraph'],
  parseDOM: [{ tag: 'p', getAttrs: dom => readBlockAttrs(dom as HTMLElement) }],
  toDOM: node => ['p', blockClass(node.attrs), 0],
};

const heading: NodeSpec = {
  ...nodes['heading'],
  parseDOM: [1, 2, 3, 4, 5, 6].map(level => ({
    tag: `h${level}`,
    getAttrs: (dom: HTMLElement) => ({ level, ...readBlockAttrs(dom) }),
  })),
  toDOM: node => [`h${node.attrs['level']}`, blockClass(node.attrs), 0],
};

const blockquote: NodeSpec = {
  ...nodes['blockquote'],
  parseDOM: [{ tag: 'blockquote', getAttrs: dom => ({ indent: readBlockAttrs(dom as HTMLElement).indent }) }],
  toDOM: node => ['blockquote', blockClass(node.attrs), 0],
};

/** ngx-editor's schema with class-based formatting, plus tables, font size and font family. Used by both blog editors. */
export const blogEditorSchema = new Schema({
  nodes: {
    ...nodes,
    paragraph,
    heading,
    blockquote,
    ...tableNodes({ tableGroup: 'block', cellContent: 'block+', cellAttributes: {} }),
  },
  marks: {
    ...marks,
    text_color: colorMark('color', 'color', 'td-c-'),
    text_background_color: colorMark('backgroundColor', 'background-color', 'td-bg-'),
    font_size,
    font_family,
  },
});
