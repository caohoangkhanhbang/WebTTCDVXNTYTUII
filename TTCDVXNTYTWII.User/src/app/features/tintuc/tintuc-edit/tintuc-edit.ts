import { Component, OnInit } from "@angular/core";
import { FormBuilder, ReactiveFormsModule, Validators } from "@angular/forms";
import { FormGroup } from "@angular/forms";

import { CKEditorModule } from "@ckeditor/ckeditor5-angular";
import ClassicEditor from "@ckeditor/ckeditor5-build-classic"

import { TinTucServices } from "../services/tintuc-service";
@Component({
    selector: 'app-tintuc-edit',
    standalone: true,
    templateUrl: './tintuc-edit.html',
    imports: [CKEditorModule, ReactiveFormsModule]
})

export class TinTucEdit implements OnInit {
    public Editor: any = ClassicEditor;
    newsForm!: FormGroup;
    selectedFile: File | null = null;
    imagePreview: string | null = null;
    constructor(private fb: FormBuilder, private tinTucServices: TinTucServices) { }


    ngOnInit(): void {
        this.newsForm = this.fb.group({
            TenTin: ['', [Validators.required]],
            MoTa: ['', [Validators.required]],
            NoiDung: ['', []],
            HienThi: [true, []],
        })
    }

    onSelectedFile(event: Event): void {
        const input = event.target as HTMLInputElement;

        if (input.files && input.files[0]) {
            const file = input.files[0];
            this.selectedFile = file;

            // 1. Thu hồi Blob URL cũ (nếu có) để giải phóng bộ nhớ
            if (this.imagePreview) {
                URL.revokeObjectURL(this.imagePreview);
            }

            // 2. Tạo Blob URL tạm thời ngắn gọn
            this.imagePreview = URL.createObjectURL(file);
        }
    }

    //Dọn dẹp URL khi Component bị tiêu hủy
    ngOnDestroy(): void {
        if (this.imagePreview) {
            URL.revokeObjectURL(this.imagePreview);
        }
    }

    onSubmit() {
        if (this.newsForm.invalid) {
            alert("Vui lòng nhập đầy đủ thông tin!");
            return;
        }

        const formData = new FormData();
        formData.append('TenTin', this.newsForm.get('TenTin')?.value);
        formData.append('MoTa', this.newsForm.get('MoTa')?.value || '');
        formData.append('NoiDung', this.newsForm.get('NoiDung')?.value || '');
        formData.append('HienThi', this.newsForm.get('HienThi')?.value.toString());

        if (this.selectedFile) {
            formData.append('file', this.selectedFile, this.selectedFile.name);
        }

        this.tinTucServices.Create(formData).subscribe({
            next: (res) => {
                alert("Thêm tin tức thành công!");
                this.newsForm.reset();
                this.selectedFile = null;
            },
            error: (error) => {
                alert("Thêm tin thất bại " + error)
            }
        })

    }

}