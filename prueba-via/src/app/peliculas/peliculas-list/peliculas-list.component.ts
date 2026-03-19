import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { PeliculaService } from '../../service/pelicula.service';

@Component({
  selector: 'app-peliculas-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './peliculas-list.component.html',
  styleUrl: './peliculas-list.component.css'
})
export class PeliculasListComponent {

  peliculas: any[] = [];

  constructor(
    private peliculaService: PeliculaService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadPeliculas();
  }

  loadPeliculas() {
    this.peliculaService.getAll().subscribe(data => {
      this.peliculas = data;
    });
  }

  nuevo() {
    this.router.navigate(['/peliculas/nuevo']);
  }

  editar(id: number) {
    this.router.navigate(['/peliculas/editar', id]);
  }

}
