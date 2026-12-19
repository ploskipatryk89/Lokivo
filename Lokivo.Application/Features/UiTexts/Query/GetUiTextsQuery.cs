using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.UiTexts.Query
{
    public record GetUiTextsQuery : IRequest<Dictionary<string, string>>;
    
    
}
