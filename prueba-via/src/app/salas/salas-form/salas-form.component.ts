import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { SalaService } from '../../service/sala.service';

@Component({
  selector: 'app-salas-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './salas-form.component.html',
  styleUrl: './salas-form.component.css'
})
export class SalasFormComponent implements OnInit {
  sala: any = {
    nombre: '',
    capacidad: 0,
    disponible: true
  };

  id: number | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private salaService: SalaService
  ) {}

  ngOnInit(): void {

    const param = this.route.snapshot.paramMap.get('id');

    if (param) {
      this.id = Number(param);

      this.salaService.getById(this.id)
        .subscribe(data => {
          this.sala = data;
        });
    }
  }

  guardar() {

    if (this.id) {

      this.salaService.update(this.id, this.sala)
        .subscribe(() => {
          this.router.navigate(['/salas']);
        });

    } else {

      this.salaService.create(this.sala)
        .subscribe(() => {
          this.router.navigate(['/salas']);
        });

    }

  }
}
