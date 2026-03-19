import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PeliculaService } from '../../service/pelicula.service';

@Component({
  selector: 'app-peliculas-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './peliculas-form.component.html',
  styleUrl: './peliculas-form.component.css'
})
export class PeliculasFormComponent implements OnInit {
  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));

    if (this.id) {
      this.peliculaService.getById(this.id).subscribe(data => {
        this.pelicula = data;
      });
    }
  }

  
pelicula: any = {
    titulo: '',
    genero: '',
    duracion: 0
  };

  id: number | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private peliculaService: PeliculaService
  ) {}

   guardar() {
    if (this.id) {
      this.peliculaService.update(this.id, this.pelicula)
        .subscribe(() => this.router.navigate(['/peliculas']));
    } else {
      this.peliculaService.create(this.pelicula)
        .subscribe(() => this.router.navigate(['/peliculas']));
    }

  }

}
