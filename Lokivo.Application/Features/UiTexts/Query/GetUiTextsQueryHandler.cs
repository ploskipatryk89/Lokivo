using Lokivo.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.UiTexts.Query
{
    public class GetUiTextsQueryHandler : IRequestHandler<GetUiTextsQuery, Dictionary<string, string>>
    {
        private readonly ILokivoDbContext _context;

        public GetUiTextsQueryHandler(ILokivoDbContext context)
        {
            _context = context;
        }

        public Task<Dictionary<string, string>> Handle(GetUiTextsQuery request, CancellationToken cancellationToken)
        {

            var texts = _context.UiTexts
                .AsNoTracking()
                .ToDictionaryAsync(text => text.Key, text => text.Value, cancellationToken);

            return texts;
        }
    }
}
