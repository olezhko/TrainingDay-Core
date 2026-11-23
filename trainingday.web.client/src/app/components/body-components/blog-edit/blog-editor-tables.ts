import { Command, EditorState } from 'prosemirror-state';
import { EditorView } from 'prosemirror-view';
import { keymap } from 'prosemirror-keymap';
import {
  addColumnAfter, addColumnBefore, addRowAfter, addRowBefore, deleteColumn, deleteRow, deleteTable,
  goToNextCell, isInTable, tableEditing, toggleHeaderRow,
} from 'prosemirror-tables';
import { ToolbarCustomMenuItem } from 'ngx-editor';

/* Tables need the table nodes from blogEditorSchema (blog-editor-schema.ts); they are saved as plain <table> HTML. */

/** Plugins to pass to `new Editor({ schema: blogEditorSchema, plugins })`: cell selection and Tab between cells. */
export function tablePlugins() {
  return [
    tableEditing(),
    keymap({ Tab: goToNextCell(1), 'Shift-Tab': goToNextCell(-1) }),
  ];
}

function insertTable(rows: number, cols: number): Command {
  return (state, dispatch) => {
    const { table, table_row, table_cell, table_header, paragraph } = state.schema.nodes;
    const cell = (type: typeof table_cell) => type.createAndFill(null, paragraph.create())!;
    const tableRows = Array.from({ length: rows }, (_, r) =>
      table_row.create(null, Array.from({ length: cols }, () => cell(r === 0 ? table_header : table_cell))));
    const tableNode = table.create(null, tableRows);

    if (!dispatch) return true;
    const tr = state.tr.replaceSelectionWith(tableNode).scrollIntoView();
    dispatch(tr);
    return true;
  };
}

interface TableAction {
  label: string;
  title: string;
  command: Command;
  /** Shown only while the cursor is inside a table. */
  inTable: boolean;
}

const actions: TableAction[] = [
  { label: '⊞ Table', title: 'Insert 3×3 table', command: insertTable(3, 3), inTable: false },
  { label: '+Row↑', title: 'Add row above', command: addRowBefore, inTable: true },
  { label: '+Row↓', title: 'Add row below', command: addRowAfter, inTable: true },
  { label: '+Col←', title: 'Add column left', command: addColumnBefore, inTable: true },
  { label: '+Col→', title: 'Add column right', command: addColumnAfter, inTable: true },
  { label: '−Row', title: 'Delete row', command: deleteRow, inTable: true },
  { label: '−Col', title: 'Delete column', command: deleteColumn, inTable: true },
  { label: 'Header', title: 'Toggle header row', command: toggleHeaderRow, inTable: true },
  { label: '✕ Table', title: 'Delete table', command: deleteTable, inTable: true },
];

/** ngx-editor toolbar item with table buttons; the row/column buttons appear when the cursor is in a table. */
export const tableMenu: ToolbarCustomMenuItem = (view: EditorView) => {
  const dom = document.createElement('div');
  dom.className = 'NgxEditor__MenuItem td-table-menu';

  const buttons = actions.map(action => {
    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'td-table-menu__btn';
    button.textContent = action.label;
    button.title = action.title;
    // mousedown + preventDefault keeps the editor's selection, like ngx-editor's own buttons.
    button.addEventListener('mousedown', e => {
      e.preventDefault();
      action.command(view.state, view.dispatch, view);
      view.focus();
    });
    dom.appendChild(button);
    return { action, button };
  });

  const update = (state: EditorState) => {
    const inTable = isInTable(state);
    for (const { action, button } of buttons) {
      button.hidden = action.inTable && !inTable;
      button.disabled = !action.command(state);
    }
  };

  update(view.state);
  return { dom, update };
};
