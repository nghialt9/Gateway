// Set privacy.file_unique_origin = false in FireFox to use.
console.log("Set privacy.file_unique_origin = false  in FireFox to use");
console.log("Set security.fileuri.strict_origin_policy = false in FireFox to use");

var CONTENT_TYPE = {
    text: "text/plain",
    json: "application/json",
    xml: "application/xml"
}

var PROPERTY = {
    Content: "Content",
    ContentType: "ContentType",
    Data: "Data",
    Type: "Type",
    Items: "Items",
    RequestID: "RequestID",
    ResponseCode: "ResponseCode",
    Function: "Function",
    Channel: "ChannelName",
    IsHasError: "IsHasError",
    ResponseTime: "ResponseTime",
    TotalTime: "TotalTime",
    Time: "Time"
}

function initDate()
{
    const today = new Date();
    const lastHour = new Date(today);
    lastHour.setHours(lastHour.getHours() - 1);

    return [lastHour, today];
}

var app = new Vue({
    el: "#app",
    computed:
    {
        getStatistic: function ()
        {
            var result = "<table style='width:100%'>";
            var total = 0;
            Object.keys(this.statistic).forEach(key => {
                const value = this.statistic[key];
                result = result.concat(`<tr><td>${key}:</td> <td>${value}</td></tr>`);
                total += value;
            });
            return result.concat(`<tr><td style="padding-top: 10px;"><b>Total:</b></td> <td>${total}</td></tr></table>`);
        }
    },
    data:
    {
        inputDate: initDate(),
        isReload: true,
        inputLimit: 5,
        inputKey01: PROPERTY.RequestID,
        inputKey02: PROPERTY.Function,
        inputValue01: "",
        inputValue02: "",
        inputShowOnlyError: false,
        inputShowRawData: false,
        inputFileFrom: 0,
        inputFileTo: 9999,


        loading: false,
        timerFilter: null,
        arrayLog: [],
        arrayResult: [],

        statistic: {},
        isShowModal: false,
        modalHeader: "",
        modalBody: "",
        modalFooter: "",
        modalIsError: false,

        calendarOptions: {
            disabledDate(time)
            {
                return time.getTime() > Date.now();
            }
            //shortcuts: [
            //    {
            //        text: "Today",
            //        onClick(picker)
            //        {
            //            picker.$emit("pick", new Date());
            //        }
            //    },
            //    {
            //        text: "Yesterday",
            //        onClick(picker)
            //        {
            //            const date = new Date();
            //            date.setTime(date.getTime() - 3600 * 1000 * 24);
            //            picker.$emit("pick", date);
            //        }
            //    },
            //    {
            //        text: "A week ago",
            //        onClick(picker)
            //        {
            //            const date = new Date();
            //            date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
            //            picker.$emit("pick", date);
            //        }
            //    }
            //]
        }
    },
    watch: {        
        inputShowRawData: function()
        {
            this.arrayResult = this.arrayResult;
        },
        
        inputValue01: function ()
        {
            this.inputValue01 = this.inputValue01.trim();
        },

        inputValue02: function () {
            this.inputValue02 = this.inputValue02.trim();
        },

        inputDate: function ()
        {
            this.isReload = true;
        },

        inputFileFrom: function(value)
        {
            this.inputFileFrom = parseInt(value, 10) || 0;
            this.isReload = true;
        },

        inputFileTo: function(value)
        {
            this.inputFileTo = parseInt(value, 10) || 9999;
            this.isReload = true;
        },

        inputLimit: function(value)
        {
            this.inputLimit = parseInt(value, 10);            
        }
    },
    methods: {
        isNumber: function (e)
        {
            e = (e) ? e : window.event;

            var charCode = (e.which) ? e.which : e.keyCode;
            if ((charCode >= 48 && charCode <= 57) || (charCode >= 96 && charCode <= 105)
                || charCode > 36 && charCode < 41
                || charCode === 8
                || charCode === 46) { 
                return true;
            }

            e.preventDefault();
            return false;
        },

        search: function()
        {
            if (this.isReload)
            {
                this.isReload = false;
                const startDate = this.inputDate[0];
                const endDate = this.inputDate[1];
                var dif = endDate - startDate;

                if (dif <= 0)
                {
                    this.showModal("Alert", "<b>Start date time</b> must be less than <b>End date time</b>.", "", true);
                    return;
                }
                else if (dif > 3600000)
                {
                    var result = confirm("Date Range is too large. It will take long time to load. Continue?");
                    if (result === false)
                    {
                        return;
                    }
                }

                this.arrayLog = [];
                this.loadLog(this.inputDate);
                return;
            }

            this.filter();
        },

        clear() {
            this.loading = true;
            this.arrayLog = [];
            this.arrayResult = [];
            this.isReload = true;
            this.statistic = {};
            this.loading = false;
        },

        showModal(header, body, footer, isError)
        {
            this.modalHeader = header;
            this.modalBody = body;
            this.modalFooter = footer;
            this.isShowModal = true;
            this.modalIsError = isError;
        },

        formatDate(value)
        {
            const date = new Date(value);
            let day = date.getDate();
            let month = date.getMonth() + 1;
            const year = date.getFullYear();

            if (month < 10)
            {
                month = `0${month}`;
            }

            if (day < 10)
            {
                day = `0${day}`;
            }

            return `${year}${month}${day}`;
        },

        formatNumber(value)
        {
            const result = `000${value}`;
            return result.substring(result.length - 3);
        },

        formatSyntax(data)
        {
            if (this.inputShowRawData || typeof data == "string")
            {
                return data;
            }

            const json = JSON.stringify(data, undefined, "\t");
            return json
                .replace(
                    /("([^\\"])*"(\s*:)?|\b(true|false|null)\b|-?\d+(?:\.\d*)?(?:[eE][+\-]?\d+)?)/g,
                    function (match)
                    {
                        var className = "number";
                        if (/^"/.test(match))
                        {
                            if (/:$/.test(match))
                            {
                                className = "key";
                            }
                            else
                            {
                                className = "string";
                            }
                        }
                        else if (/true|false/.test(match))
                        {
                            className = "boolean";
                        }
                        else if (/null/.test(match))
                        {
                            className = "null";
                        }

                        return `<span class="${className}">${match}</span>`;
                    });
        },

        loadLog(date)
        {
            this.loading = true;
            this.statistic = {};
            this.getData(date, this.inputFileFrom);
        },

        getData(date, number)
        {
            const url = `./${this.formatDate(date[0])}/Transaction_${this.formatNumber(number)}.json`;
            const myInit = {
                method: "GET",
                mode: "cors"
            };
            const request = new Request(url, myInit);
            const startDate = parseInt(date[0].toTimeString().substring(0, 8).replace(/:/g, ""), 10) * 1000;
            const endDate = parseInt(date[1].toTimeString().substring(0, 8).replace(/:/g, ""), 10) * 1000 + 999;
            
            fetch(request)
                .then(response => response.text()).then(text =>
                {
                    var isContinue = isNaN(this.inputFileTo) || this.inputFileTo >= number + 1;
                    const results = [];

                    const json = `[${text.slice(1)}]`;
                    const jsonArray = JSON.parse(json);
                    for (let i = 0; i < jsonArray.length; i++)
                    {
                        const jsonData = jsonArray[i];
                        const time = parseInt(jsonData[PROPERTY.Items][0][PROPERTY.Time].replace(/:/g, ""), 10);

                        if (time < startDate)
                        {
                            continue;
                        }
                        else if (time > endDate)
                        {
                            if (this.arrayLog.length === 0)
                            {
                                if (endDate <= 10000000)
                                {
                                    results.push(jsonData);
                                }

                                continue;
                            }

                            isContinue = false;
                            break;
                        }
                        else
                        {
                            results.push(jsonData);
                        }
                    }

                    const jsonObject = this.rebuild(results);
                    this.arrayLog = this.arrayLog.concat(jsonObject);

                    if (isContinue)
                    {
                        this.getData(date, number + 1);
                    }
                    else
                    {
                        number++;
                        throw "Stop due to exceed end time.";
                    }
                })
                .catch(e =>
                {
                    var count = number - 1;
                    if (count < 0)
                    {
                        count = 0;
                    }

                    console.log(e);
                    console.log("Stop at file " + this.formatNumber(count));
                    this.loading = false;
                    this.arrayLog.reverse();
                    this.arrayResult = this.arrayLog.slice(0, this.inputLimit);
                    if (this.arrayLog &&
                        this.arrayLog.length > 0)
                    {
                        this.filter();
                    }
                });
        },

        rebuild(jsonArray)
        {
            for (let i = 0; i < jsonArray.length; i++)
            {
                const jsonObject = jsonArray[i];
                const functionName = jsonObject[PROPERTY.Items][0][PROPERTY.Content][PROPERTY.Function];
                this.calculateStatistic(functionName);

                for (let j = 0; j < jsonObject[PROPERTY.Items].length; j++)
                {
                    const item = jsonObject[PROPERTY.Items][j];
                    if (typeof item[PROPERTY.Content] !== "object"
                        || item[PROPERTY.ContentType] !== CONTENT_TYPE.json)
                    {
                        continue;
                    }

                    const json = item[PROPERTY.Content][PROPERTY.Data];
                    if (typeof json === "string" && json.length > 0)
                    {
                        item[PROPERTY.Content][PROPERTY.Data] = JSON.parse(json);
                    }
                }
            }

            return jsonArray;
        },

        calculateStatistic(functionName)
        {
            if (typeof functionName !== "string")
            {
                return;
            }

            var statistic = this.statistic;
            var result = statistic[functionName];
            if (typeof result != "undefined")
            {
                result++;
            }
            else
            {
                result = 1;
            }
            statistic[functionName] = result;
        },

        contain(data, input, supportUnicode)
        {
            if (typeof data !== "string")
            {
                return false;
            }

            let value = data.trim().toLowerCase();
            if (supportUnicode)
            {
                value = this.removeUnicode(value);
            }

            return value.indexOf(input) !== -1;
        },

        filter()
        {
            clearTimeout(this.timerFilter);
            this.loading = true;
            this.timerFilter = setTimeout(function () {
                const key01 = app.inputKey01;
                const key02 = app.inputKey02;
                const value01 = app.removeUnicode(app.inputValue01.trim().toLowerCase());
                const value02 = app.removeUnicode(app.inputValue02.trim().toLowerCase());
                const limit = app.inputLimit;
                const showOnlyError = app.inputShowOnlyError;

                // Build Filter Value
                var range = {};
                switch (key01) {
                    case PROPERTY.ResponseTime:
                    case PROPERTY.TotalTime:
                        var arr = value.split(";");
                        var min = parseFloat(arr[0], 10);
                        var max = parseFloat(arr[1], 10);

                        min = isNaN(min) ? 0 : min;
                        max = isNaN(max) ? 100 : max;
                        range =
                        {
                            min: min,
                            max: max
                        };
                        break;
                }

                // Filter by Value
                let count = 0;
                app.arrayResult = new Array();
                for (let i = 0; i < app.arrayLog.length; i++)
                {
                    const log = app.arrayLog[i];
                    if (showOnlyError && log[PROPERTY.IsHasError] === false)
                    {
                        continue;
                    }

                    if (value01.length > 0)
                    {
                        if (app.filterValue(log, key01, value01) === false)
                        {
                            continue;
                        }
                    }

                    if (value02.length > 0)
                    {
                        if (app.filterValue(log, key02, value02) === false)
                        {
                            continue;
                        }
                    }


                    app.arrayResult.push(log);
                    count++;
                    if (count === limit)
                    {
                        break;
                    }
                }

                app.loading = false;
            }, 1000);
        },

        filterValue(log, key, value)
        {
            switch (key) {
            case PROPERTY.RequestID:
            case PROPERTY.ResponseCode:
                if (app.contain(log[key], value, false) === false) {
                    return false;
                }
                break;


            case PROPERTY.Channel:
            case PROPERTY.Function:
                if (app.filterProperty(log[PROPERTY.Items], key, value) === false) {
                    return false;
                }
                break;

            case PROPERTY.ResponseTime:
            case PROPERTY.TotalTime:
                var time = parseFloat(log[key], 10);
                if (time < range.min || time > range.max) {
                    return false;
                }
                break;

            // Data
            default:
                if (app.filterData(log[PROPERTY.Items], value) === false) {
                    return false;
                }
                break;
            }

            return true;
        },

        filterProperty(items, key, value)
        {
            let isFound = false;
            for (let j = 0; j < items.length; j++)
            {
                const item = items[j];
                if (item[PROPERTY.Type] !== "RequestData")
                {
                    continue;
                }

                if (app.contain(item[PROPERTY.Content][key], value, false))
                {
                    isFound = true;
                    break;
                }
            }

            return isFound;
        },

        filterData(items, value)
        {
            let isFound = false;
            for (let j = 0; j < items.length; j++)
            {
                const item = items[j];
                if (item[PROPERTY.ContentType] === CONTENT_TYPE.json)
                {
                    const data = item[PROPERTY.Content][PROPERTY.Data];
                    for (const property in data)
                    {
                        if (data.hasOwnProperty(property) === false)
                        {
                            continue;
                        }

                        if (app.contain(data[property], value, true))
                        {
                            isFound = true;
                            break;
                        }
                    }

                    if (isFound)
                    {
                        break;
                    }
                }
                else
                {
                    isFound = app.contain(item[PROPERTY.Content], value, true);
                }
            }

            return isFound;
        },

        copy(key)
        {
            const element = this.$refs[key][0];
            var range, selection;

            if (element.tagName.toLowerCase() === "input")
            {
                element.select();
                document.execCommand("Copy");
                element.blur();
            }
            else if (window.getSelection)
            {
                range = document.createRange();
                range.selectNodeContents(element);

                selection = window.getSelection();
                selection.removeAllRanges();
                selection.addRange(range);
                document.execCommand("Copy");
                selection.removeAllRanges();
            }
            else if (document.body.createTextRange)
            {
                range = document.body.createTextRange();
                range.moveToElementText(element);
                range.select();
                document.execCommand("Copy");
            }
            else
            {
                return;
            }
        },

        scrollToTop()
        {
            document.getElementsByTagName("body")[0].scrollTop = 0;
        },

        removeUnicode(value)
        {
            return value
                .replace(/à|á|ạ|ả|ã|â|ầ|ấ|ậ|ẩ|ẫ|ă|ằ|ắ|ặ|ẳ|ẵ/g, "a")
                .replace(/À|Á|Ạ|Ả|Ã|Â|Ầ|Ấ|Ậ|Ẩ|Ẫ|Ă|Ằ|Ắ|Ặ|Ẳ|Ẵ/g, "A")
                .replace(/è|é|ẹ|ẻ|ẽ|ê|ề|ế|ệ|ể|ễ/g, "e")
                .replace(/È|É|Ẹ|Ẻ|Ẽ|Ê|Ề|Ế|Ệ|Ể|Ễ/g, "E")
                .replace(/ì|í|ị|ỉ|ĩ/g, "i")
                .replace(/Ì|Í|Ị|Ỉ|Ĩ/g, "I")
                .replace(/ò|ó|ọ|ỏ|õ|ô|ồ|ố|ộ|ổ|ỗ|ơ|ờ|ớ|ợ|ở|ỡ/g, "o")
                .replace(/Ò|Ó|Ọ|Ỏ|Õ|Ô|Ồ|Ố|Ộ|Ổ|Ỗ|Ơ|Ờ|Ớ|Ợ|Ở|Ỡ/g, "O")
                .replace(/ù|ú|ụ|ủ|ũ|ư|ừ|ứ|ự|ử|ữ/g, "u")
                .replace(/Ù|Ú|Ụ|Ủ|Ũ|Ư|Ừ|Ứ|Ự|Ử|Ữ/g, "U")
                .replace(/ỳ|ý|ỵ|ỷ|ỹ/g, "y")
                .replace(/Ỳ|Ý|Ỵ|Ỷ|Ỹ/g, "Y")
                .replace(/đ/g, "d")
                .replace(/Đ/g, "D");
        }
    }
});

Vue.component(
    "modal",
    {
        template: "#modal-template",
        props: ["modalHeader", "modalBody", "modalFooter"]
    });