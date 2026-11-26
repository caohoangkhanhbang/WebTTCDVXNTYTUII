import { Component } from "@angular/core";
import { OnInit } from "@angular/core";
import { TinTucServices } from "../services/tintuc-service";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";
import { finalize } from "rxjs";
import { environment } from "../../../../environments/environment";
import { DatePipe } from "@angular/common";
import { signal } from "@angular/core";

@Component({
    selector: 'app-tintuc',
    standalone: true,
    templateUrl: './tintuc-list.html',
    imports: [DatePipe]
})

export class TinTuc implements OnInit {
    constructor(private tinTucServices: TinTucServices) { }

    TinTucArray = signal<any[]>([]);
    isLoading: boolean = true;
    error: any = null;
    baseCdnUrl: string = environment.cdnUrl;

    ngOnInit(): void {
        this.LoadTinTuc();
    }
    
    LoadTinTuc() {
        this.tinTucServices.TinTucList().pipe(
            finalize(() => this.isLoading = false),
            // takeUntilDestroyed()
        ).subscribe({
            next: (data) => this.TinTucArray.set(data),
            error: (er) => this.error = er
        });
    }

}