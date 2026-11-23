import { ChangeDetectionStrategy, Component, DestroyRef, ElementRef, Input, OnInit, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Editor, ToolbarCustomMenuItem } from 'ngx-editor';

/**
 * Renders custom toolbar items (tables, fonts, clear formatting) inside <ngx-editor-menu [customMenuRef]>.
 * ngx-editor 17 accepts functions in `toolbar` by type, but its menu template never renders them.
 */
@Component({
  selector: 'app-editor-menu-items',
  standalone: true,
  template: '',
  styles: [':host { display: inline-flex; flex-wrap: wrap; align-items: center; }'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EditorMenuItemsComponent implements OnInit {
  @Input({ required: true }) editor!: Editor;
  @Input({ required: true }) items: ToolbarCustomMenuItem[] = [];

  private host = inject(ElementRef<HTMLElement>);
  private destroyRef = inject(DestroyRef);
  private isBrowser = isPlatformBrowser(inject(PLATFORM_ID));

  ngOnInit(): void {
    if (!this.isBrowser) return;

    const view = this.editor.view;
    const rendered = this.items.map(item => item(view));
    for (const { dom } of rendered) {
      this.host.nativeElement.appendChild(dom);
    }

    this.editor.update
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(v => rendered.forEach(r => r.update(v.state)));
  }
}
