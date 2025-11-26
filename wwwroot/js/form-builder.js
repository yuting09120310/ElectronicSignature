// 動態表單生成器
window.FormBuilder = {
    renderForm: function(schema, containerId, data = {}) {
        const container = document.getElementById(containerId);
        if (!container || !schema || !schema.Fields) return;
        
        let html = '';
        schema.Fields.forEach(field => {
            html += this.renderField(field, data[field.Name] || '');
        });
        
        container.innerHTML = html;
    },
    
    renderField: function(field, value) {
        let html = `<div class="mb-3">`;
        html += `<label class="form-label">${field.Label}${field.Required ? ' <span class="text-danger">*</span>' : ''}</label>`;
        
        switch(field.Type) {
            case 'text':
                html += `<input type="text" name="${field.Name}" class="form-control" placeholder="${field.Placeholder || ''}" value="${value}" ${field.Required ? 'required' : ''}>`;
                break;
            case 'number':
                html += `<input type="number" name="${field.Name}" class="form-control" placeholder="${field.Placeholder || ''}" value="${value}" ${field.Required ? 'required' : ''}>`;
                break;
            case 'date':
                html += `<input type="date" name="${field.Name}" class="form-control" value="${value}" ${field.Required ? 'required' : ''}>`;
                break;
            case 'textarea':
                html += `<textarea name="${field.Name}" class="form-control" rows="3" placeholder="${field.Placeholder || ''}" ${field.Required ? 'required' : ''}>${value}</textarea>`;
                break;
            case 'select':
                html += `<select name="${field.Name}" class="form-control" ${field.Required ? 'required' : ''}>`;
                html += '<option value="">請選擇</option>';
                if (field.Options) {
                    field.Options.forEach(opt => {
                        html += `<option value="${opt}" ${value === opt ? 'selected' : ''}>${opt}</option>`;
                    });
                }
                html += '</select>';
                break;
            case 'file':
                html += `<input type="file" name="${field.Name}" class="form-control" ${field.Required ? 'required' : ''}>`;
                break;
            case 'checkbox':
                html += `<div class="form-check">`;
                html += `<input type="checkbox" name="${field.Name}" class="form-check-input" value="true" ${value === 'true' || value === true ? 'checked' : ''}>`;
                html += `<label class="form-check-label">${field.Label}</label>`;
                html += `</div>`;
                break;
        }
        
        html += `</div>`;
        return html;
    },
    
    collectFormData: function(containerId) {
        const container = document.getElementById(containerId);
        if (!container) return {};
        
        const formData = {};
        const inputs = container.querySelectorAll('input, select, textarea');
        
        inputs.forEach(input => {
            if (input.type === 'checkbox') {
                formData[input.name] = input.checked;
            } else if (input.type === 'file') {
                formData[input.name] = input.files[0]?.name || '';
            } else {
                formData[input.name] = input.value;
            }
        });
        
        return formData;
    },
    
    validateForm: function(containerId) {
        const container = document.getElementById(containerId);
        if (!container) return false;
        
        const requiredInputs = container.querySelectorAll('[required]');
        let isValid = true;
        
        requiredInputs.forEach(input => {
            if (!input.value) {
                input.classList.add('is-invalid');
                isValid = false;
            } else {
                input.classList.remove('is-invalid');
            }
        });
        
        return isValid;
    }
};

// 表單設計器
window.FormDesigner = {
    fields: [],
    stages: [],
    
    init: function(initialData) {
        if (initialData && initialData.Schema && initialData.Schema.Fields) {
            this.fields = initialData.Schema.Fields;
        }
        if (initialData && initialData.Stages) {
            this.stages = initialData.Stages;
        }
        this.renderFields();
        this.renderStages();
        this.updatePreview();
    },
    
    addField: function() {
        const field = {
            Name: 'field' + (this.fields.length + 1),
            Type: 'text',
            Label: '新欄位',
            Required: false,
            Options: []
        };
        this.fields.push(field);
        this.renderFields();
        this.updatePreview();
    },
    
    removeField: function(index) {
        this.fields.splice(index, 1);
        this.renderFields();
        this.updatePreview();
    },
    
    renderFields: function() {
        const container = document.getElementById('fieldsContainer');
        if (!container) return;
        
        let html = '';
        this.fields.forEach((field, index) => {
            html += `
                <div class="card mb-2">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-3">
                                <input type="text" class="form-control form-control-sm" placeholder="欄位名稱" 
                                    value="${field.Name}" onchange="FormDesigner.updateField(${index}, 'Name', this.value)">
                            </div>
                            <div class="col-md-3">
                                <select class="form-control form-control-sm" onchange="FormDesigner.updateField(${index}, 'Type', this.value)">
                                    <option value="text" ${field.Type === 'text' ? 'selected' : ''}>文字</option>
                                    <option value="number" ${field.Type === 'number' ? 'selected' : ''}>數字</option>
                                    <option value="date" ${field.Type === 'date' ? 'selected' : ''}>日期</option>
                                    <option value="textarea" ${field.Type === 'textarea' ? 'selected' : ''}>多行文字</option>
                                    <option value="select" ${field.Type === 'select' ? 'selected' : ''}>下拉選單</option>
                                    <option value="file" ${field.Type === 'file' ? 'selected' : ''}>檔案</option>
                                    <option value="checkbox" ${field.Type === 'checkbox' ? 'selected' : ''}>核取方塊</option>
                                </select>
                            </div>
                            <div class="col-md-4">
                                <input type="text" class="form-control form-control-sm" placeholder="欄位標籤" 
                                    value="${field.Label}" onchange="FormDesigner.updateField(${index}, 'Label', this.value)">
                            </div>
                            <div class="col-md-2 text-end">
                                <button class="btn btn-sm btn-danger" onclick="FormDesigner.removeField(${index})">
                                    <i class="bi bi-trash"></i>
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            `;
        });
        
        container.innerHTML = html || '<p class="text-muted">尚無欄位，請點擊上方按鈕新增</p>';
    },
    
    updateField: function(index, key, value) {
        this.fields[index][key] = value;
        this.updatePreview();
    },
    
    addStage: function() {
        const stage = {
            StageOrder: this.stages.length + 1,
            StageName: '審核關卡 ' + (this.stages.length + 1),
            ApproverDepartmentId: null,
            ApproverUserId: null,
            IsFinalStage: false
        };
        this.stages.push(stage);
        this.renderStages();
    },
    
    renderStages: function() {
        const container = document.getElementById('stagesContainer');
        if (!container) return;
        
        let html = '';
        this.stages.forEach((stage, index) => {
            html += `
                <div class="card mb-2">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-5">
                                <input type="text" class="form-control form-control-sm" placeholder="關卡名稱" 
                                    value="${stage.StageName || ''}" onchange="FormDesigner.updateStage(${index}, 'StageName', this.value)">
                            </div>
                            <div class="col-md-3">
                                <select class="form-control form-control-sm" onchange="FormDesigner.updateStage(${index}, 'ApproverDepartmentId', this.value)">
                                    <option value="">指定部門主管</option>
                                </select>
                            </div>
                            <div class="col-md-2">
                                <div class="form-check">
                                    <input type="checkbox" class="form-check-input" ${stage.IsFinalStage ? 'checked' : ''} 
                                        onchange="FormDesigner.updateStage(${index}, 'IsFinalStage', this.checked)">
                                    <label class="form-check-label">最終關卡</label>
                                </div>
                            </div>
                            <div class="col-md-2 text-end">
                                <button class="btn btn-sm btn-danger" onclick="FormDesigner.removeStage(${index})">
                                    <i class="bi bi-trash"></i>
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            `;
        });
        
        container.innerHTML = html || '<p class="text-muted">尚無簽核關卡，請點擊上方按鈕新增</p>';
    },
    
    updateStage: function(index, key, value) {
        this.stages[index][key] = value;
    },
    
    removeStage: function(index) {
        this.stages.splice(index, 1);
        this.renderStages();
    },
    
    updatePreview: function() {
        const preview = document.getElementById('previewContainer');
        if (!preview) return;
        
        let html = '<form>';
        this.fields.forEach(field => {
            html += FormBuilder.renderField(field, '');
        });
        html += '</form>';
        
        preview.innerHTML = html;
    },
    
    getData: function() {
        return {
            FormId: document.getElementById('formId')?.value || null,
            FormName: document.getElementById('formName')?.value || '',
            Description: document.getElementById('formDescription')?.value || '',
            Schema: {
                Title: document.getElementById('formName')?.value || '',
                Fields: this.fields
            },
            Stages: this.stages
        };
    }
};
