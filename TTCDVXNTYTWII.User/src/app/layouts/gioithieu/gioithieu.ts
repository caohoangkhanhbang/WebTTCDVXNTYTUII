import { Component } from "@angular/core";
import { environment } from "../../../environments/environment";
@Component({
    selector: 'app-gioithieu',
    templateUrl: './gioithieu.html',
    standalone: true
})

export class GioiThieu {
    baseCdnUrl = environment.cdnUrl;
}