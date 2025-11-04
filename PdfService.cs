using Microsoft.AspNetCore.Mvc;
using DinkToPdf;
using DinkToPdf.Contracts;
using EventEaseSystem.Core.Models;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public interface IPdfService
    {
        Task<byte[]> GenerateBookingConfirmationAsync(Booking booking);
        Task<byte[]> GenerateEventScheduleAsync(Event @event);
        Task<byte[]> GenerateVenueBookingReportAsync(Venue venue, DateTime startDate, DateTime endDate);
    }

    public class PdfService : IPdfService
    {
        private readonly IConverter _pdfConverter;
        private readonly ILogger<PdfService> _logger;

        public PdfService(IConverter pdfConverter, ILogger<PdfService> logger)
        {
            _pdfConverter = pdfConverter;
            _logger = logger;
        }

        public async Task<byte[]> GenerateBookingConfirmationAsync(Booking booking)
        {
            try
            {
                var html = $"<html>
                    < head >
                        < style >
                            body { { font - family: Arial, sans - serif; } }
                            .header { { text - align: center; margin - bottom: 30px; } }
                            .content { { padding: 20px; } }
                            .details { { margin: 10px 0; } }
                        </ style >
                    </ head >
                    < body >
                        < div class="header">
                            <h1>Booking Confirmation</h1>
                        </div>
                        <div class="content">
                            <div class="details">
                                <p><strong>Event:</strong> {booking.Event.EventName
    }</p>
                                <p><strong>Venue:</strong> {booking.Venue.VenueName
}</ p >
                                < p >< strong > Date:</ strong > { booking.BookingDate.ToString("dd/MM/yyyy")}</ p >
                                < p >< strong > Customer:</ strong > { booking.CustomerName}</ p >
                                < p >< strong > Email:</ strong > { booking.CustomerEmail}</ p >
                                < p >< strong > Phone:</ strong > { booking.CustomerPhone}</ p >
                                < p >< strong > Price:</ strong > ${ booking.Event.Price}</ p >
                            </ div >
                        </ div >
                    </ body >
                </ html > ";

                var pdf = await ConvertHtmlToPdfAsync(html);
return pdf;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate booking confirmation PDF");
throw new InvalidOperationException("Failed to generate PDF", ex);
            }
        }

        public async Task<byte[]> GenerateEventScheduleAsync(Event @event)
{
    try
    {
        var html = $"<html>
            < head >

                < style >
                    body { { font - family: Arial, sans-serif; }}
                            .header {{ text-align: center; margin - bottom: 30px; }}
                            .content {{ padding: 20px; }}
                            .details {{ margin: 10px 0; }}
                        </ style >
                    </ head >
                    < body >
                        < div class= "header" >
                            < h1 > Event Schedule </ h1 >
                        </ div >
                        < div class= "content" >
                            < div class= "details" >
                                < p >< strong > Event:</ strong > { @event.EventName}</ p >
                                < p >< strong > Date:</ strong > { @event.EventDate.ToString("dd/MM/yyyy")}</ p >
                                < p >< strong > Venue:</ strong > { @event.Venue.VenueName}</ p >
                                < p >< strong > Price:</ strong > ${ @event.Price}</ p >
                            </ div >
                        </ div >
                    </ body >
                </ html > ";

                var pdf = await ConvertHtmlToPdfAsync(html);
return pdf;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate event schedule PDF");
throw new InvalidOperationException("Failed to generate PDF", ex);
            }
        }

        public async Task<byte[]> GenerateVenueBookingReportAsync(Venue venue, DateTime startDate, DateTime endDate)
{
    try
    {
        var bookings = venue.Bookings
            .Where(b => b.BookingDate >= startDate && b.BookingDate <= endDate)
            .OrderBy(b => b.BookingDate);

        var html = $"<html>
            < head >

                < style >
                    body { { font - family: Arial, sans-serif; }}
                            .header {{ text-align: center; margin - bottom: 30px; }}
                            .content {{ padding: 20px; }}
                            table {{ width: 100 %; border - collapse: collapse; }}
                            th, td {{ border: 1px solid #ddd; padding: 8px; }}
                            th {{ background-color: #f4f4f4; }}
                        </ style >
                    </ head >
                    < body >
                        < div class= "header" >
                            < h1 > Venue Booking Report</h1>
                        </div>
                        <div class= "content" >
                            < h2 >{ venue.VenueName}</ h2 >
                            < p > Report Period: { startDate.ToString("dd/MM/yyyy")}
to {endDate.ToString("dd/MM/yyyy")}</ p >
                            < table >
                                < thead >
                                    < tr >
                                        < th > Date </ th >
                                        < th > Event </ th >
                                        < th > Customer </ th >
                                        < th > Price </ th >
                                    </ tr >
                                </ thead >
                                < tbody > ";

                foreach (var booking in bookings)
{
    html += $"<tr>
        < td >{ booking.BookingDate.ToString("dd/MM/yyyy")}</ td >

        < td >{ booking.Event.EventName}</ td >

        < td >{ booking.CustomerName}</ td >

        < td >${ booking.Event.Price}</ td >

    </ tr > ";
                }

html += "</tbody></table></div></body></html>";

var pdf = await ConvertHtmlToPdfAsync(html);
return pdf;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate venue booking report PDF");
throw new InvalidOperationException("Failed to generate PDF", ex);
            }
        }

        private async Task<byte[]> ConvertHtmlToPdfAsync(string html)
{
    var globalSettings = new GlobalSettings
    {
        ColorMode = ColorMode.Color,
        Orientation = Orientation.Portrait,
        PaperSize = PaperKind.A4,
        Margins = new MarginSettings { Top = 10 }
    };

    var objectSettings = new ObjectSettings
    {
        PagesCount = true,
        HtmlContent = html,
        WebSettings = { DefaultEncoding = "utf-8" },
        HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "[page]" },
        FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "[page]" }
    };

    var pdf = _pdfConverter.Convert(new HtmlToPdfDocument()
    {
        GlobalSettings = globalSettings,
        Objects = { objectSettings }
    });

    return pdf;
}
    }
}
