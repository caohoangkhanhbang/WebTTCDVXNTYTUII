import { Component } from "@angular/core";
import { OnInit } from "@angular/core";
import { TinTucServices } from "../services/tintuc-service";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";
import { finalize } from "rxjs";

@Component({
    selector: 'app-tintuc',
    standalone: true,
    templateUrl: './tintuc-list.html'
})

export class TinTuc implements OnInit {
    constructor(private tinTucServices: TinTucServices) { }

    TinTucArray: any[] = [];
    isLoading: boolean = true;
    error: any = null;

    ngOnInit(): void {
        this.LoadTinTuc();
    }
    
    LoadTinTuc() {
        this.tinTucServices.TinTucList().pipe(
            finalize(() => this.isLoading = false),
            takeUntilDestroyed()
        ).subscribe({
            next: (data) => this.TinTucArray = data,
            error: (er) => this.error = er
        });
    }

}