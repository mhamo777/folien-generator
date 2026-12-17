import { Component, signal, computed } from '@angular/core';
import pptxgen from 'pptxgenjs';
import { Slide } from './slide';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  // Eingabe
  text = signal('');
  slideCount = signal(5);

  // Ergebnis
  slides = signal<Slide[]>([]);
  selected = signal(0);
  current = computed(() => this.slides()[this.selected()]);

  // Tag 1: Beispiel-Folien (Tag 2 kommt hier die KI rein)
  generate() {
    const demo: Slide[] = [
      { title: 'E-Autos im Alltag', bullets: ['Lohnt sich ein E-Auto für mich?', 'Reichweite, Laden und Kosten im Überblick'] },
      { title: 'Reichweite', bullets: ['Für tägliche Pendelstrecken meist ausreichend', 'Lange Fahrten brauchen mehr Planung'] },
      { title: 'Laden', bullets: ['Zuhause bequem an der Wallbox', 'Unterwegs an Schnellladern'] },
      { title: 'Kosten', bullets: ['Anschaffung teurer als beim Verbrenner', 'Strom und Wartung günstiger'] },
      { title: 'Fazit', bullets: ['Ideal für Pendler mit kurzen Strecken', 'Für Vielfahrer gut planen'] },
    ];
    this.slides.set(demo.slice(0, this.slideCount()));
    this.selected.set(0);
  }

  select(i: number) {
    this.selected.set(i);
  }

  // Echte .pptx-Datei erzeugen
  async downloadPptx() {
    const pres = new pptxgen();
    pres.layout = 'LAYOUT_16x9';

    for (const s of this.slides()) {
      const slide = pres.addSlide();
      slide.background = { color: '1B2B6B' };
      slide.addText(s.title, {
        x: 0.6, y: 0.5, w: 8.8, h: 1,
        fontSize: 34, bold: true, color: 'FFFFFF', fontFace: 'Arial',
      });
      slide.addText(
        s.bullets.map((b) => ({ text: b, options: { bullet: true } })),
        { x: 0.6, y: 1.7, w: 8.8, h: 3.2, fontSize: 20, color: 'E6EBFF', valign: 'top' },
      );
    }

    await pres.writeFile({ fileName: 'folien.pptx' });
  }
}
