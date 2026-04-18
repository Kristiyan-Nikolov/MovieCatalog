using MovieCatalog.Models;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json;


namespace MovieCatalog
{
    public class MovieTests
    {
        private RestClient client;
        private static string lastMovieId;
        private string url = "http://144.91.123.158:5000";
        private string email = "kriso_nikolov@test.test";
        private string password = "12345678";
        private string accessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiI3MDk1Y2FlOS01ZDEyLTRjN2UtYmZiZi1iYThiY2FkMGUxNjUiLCJpYXQiOiIwNC8xOC8yMDI2IDA2OjUxOjQxIiwiVXNlcklkIjoiM2Q0NzY4NTMtNzdmZS00NjdiLTYyOTAtMDhkZTc2OTcxYWI5IiwiRW1haWwiOiJrcmlzb19uaWtvbG92QHRlc3QudGVzdCIsIlVzZXJOYW1lIjoiZGZnaGdmaGdmIiwiZXhwIjoxNzc2NTE2NzAxLCJpc3MiOiJNb3ZpZUNhdGFsb2dfQXBwX1NvZnRVbmkiLCJhdWQiOiJNb3ZpZUNhdGFsb2dfV2ViQVBJX1NvZnRVbmkifQ.olDiN-ciwRkYBfTfHdZBkHMgMmE-R7uyeUIPUzscHts";
        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken;
            if (string.IsNullOrEmpty(accessToken))
            {
                jwtToken = accessToken;
            }
            else
            {
                jwtToken = GetJwtToken(email, password);
            }
            var options = new RestClientOptions(url)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };
            this.client = new RestClient(options);
        }
        public string GetJwtToken(string email, string password)
        {
            var tempClient = new RestClient(url);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { email, password });
            var response = tempClient.Post(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
                var token = content.GetProperty("accessToken").GetString();
                if (string.IsNullOrEmpty(token))
                {
                    throw new Exception("token not found");
                }
                return token;
            }
            else
            {
                throw new InvalidOperationException($"Failed to authenticate. Status code: {response.StatusCode}, Response: {response.Content}");
            }

        }
        [Order(0)]
        [Test]
        public void CreateMovie_WithValidData_ShouldReturnSuccess()
        {
            var movieData = new MovieDto
            {
                Title = "Godfather",
                Description = "Best movie ever"
            };
            var request = new RestRequest("/api/Movie/Create", Method.Post);
            request.AddJsonBody(movieData);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var responseContent = JsonSerializer.Deserialize<ApiResponseDto>(response.Content);
            Assert.That(responseContent.Movie.Id, Is.Not.Null);
            lastMovieId = responseContent.Movie.Id;
            Assert.That(responseContent.Msg, Is.EqualTo("Movie created successfully!"));
        }
        [Order(1)]
        [Test]
        public void EditMovie_WithValidData_ShouldReturnSuccess()
        {
            Console.WriteLine(lastMovieId); // for debugging reasons
            var movieDataEdit = new MovieDto
            {
                Title = "Godfather_edit",
                Description = "Best movie no need for edit"
            };
            var request = new RestRequest("/api/Movie/Edit/", Method.Put);
            request.AddQueryParameter("movieId", lastMovieId);
            request.AddJsonBody(movieDataEdit);
            var response = this.client.Execute(request);
            var responseContent = JsonSerializer.Deserialize<ApiResponseDto>(response.Content);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseContent.Msg, Is.EqualTo("Movie edited successfully!"));
        }
        [Order(2)]
        [Test]
        public void GetAllMovies_ShouldReturnSuccess()
        {
            var request = new RestRequest("/api/Catalog/All", Method.Get);
            var response = this.client.Execute(request);
            List<MovieDto> responseData = JsonSerializer.Deserialize<List<MovieDto>>(response.Content);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData, Is.Not.Empty);
            Assert.That(responseData.Count, Is.GreaterThanOrEqualTo(1));
        }
        [Order(3)]
        [Test]
        public void DeleteMovie_ShouldReturnSuccess()
        {
            var request = new RestRequest("/api/Movie/Delete", Method.Delete);
            request.AddQueryParameter("movieId", lastMovieId);
            var response = this.client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDto>(response.Content);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseData.Msg, Is.EqualTo("Movie deleted successfully!"));
        }
        [Order(4)]
        [Test]
        public void CreateMovie_WithInvalidData_ShouldReturnError()
        {
            var movieData = new MovieDto
            {
                Title = "",
                Description = ""
            };
            var request = new RestRequest("/api/Movie/Create", Method.Post);
            request.AddJsonBody(movieData);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            var errorResponse = JsonSerializer.Deserialize<ErrorResponseDto>(response.Content);
            Assert.That(errorResponse, Is.Not.Null);
            Assert.That(errorResponse.Errors, Contains.Key("Title"));
            Assert.That(errorResponse.Errors["Title"], Does.Contain("The Title field is required."));

            Assert.That(errorResponse.Errors, Contains.Key("Description"));
            Assert.That(errorResponse.Errors["Description"], Does.Contain("The Description field is required."));
        }

        [Order(5)]
        [Test]  
        public void EditMovie_WithInvalidId_ShouldReturnError()
        {
            var movieDataEdit = new MovieDto
            {
                Title = "Godfather_edit",
                Description = "Best movie no need for edit"
            };
            var request = new RestRequest("/api/Movie/Edit/", Method.Put);
            request.AddQueryParameter("movieId", lastMovieId+1);
            request.AddJsonBody(movieDataEdit);
            var response = this.client.Execute(request);
            var responseContent = JsonSerializer.Deserialize<ApiResponseDto>(response.Content);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(responseContent.Msg, Is.EqualTo("Unable to edit the movie! Check the movieId parameter or user verification!"));
        }
        [Order(6)]
        [Test]
        public void DeleteMovie_WithInvalidId_ShouldReturnError()
        {
            var request = new RestRequest("/api/Movie/Delete", Method.Delete);
            request.AddQueryParameter("movieId", lastMovieId+1);
            var response = this.client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDto>(response.Content);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(responseData.Msg, Is.EqualTo("Unable to delete the movie! Check the movieId parameter or user verification!"));
        }
        [OneTimeTearDown]
        public void TearDown()
        {
            this.client.Dispose();
        }

    }
}