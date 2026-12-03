using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomainUnitTests;

public class UeUnitTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public async Task CreateUeUseCase()
    {
        long idUe = 1;
        String numeroUe = "Ue1";
        string intitule = "Programmation";

        // On crée l'Ue qui doit être ajoutée en base
        Ue ueAvant = new Ue{NumeroUe = numeroUe, Intitule = intitule};

        // On initialise une fausse datasource qui va simuler un UeRepository
        var mockUe = new Mock<IUeRepository>();

        // Il faut ensuite aller dans le use case pour simuler les appels des fonctions vers la datasource
        // Nous devons simuler FindByCondition et Create
        // On dit à ce mock que l'Ue n'existe pas déjà
        mockUe
            .Setup(repo=>repo.FindByConditionAsync(u=>u.NumeroUe.Equals(numeroUe)))
            .ReturnsAsync(new List<Ue>());
        // On lui dit que l'ajout d'une Ue renvoie une Ue avec l'Id 1
        Ue ueFinale =new Ue{Id=idUe,NumeroUe= numeroUe, Intitule = intitule};
        mockUe.Setup(repo=>repo.CreateAsync(ueAvant)).ReturnsAsync(ueFinale);

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto=>facto.UeRepository()).Returns(mockUe.Object);

        // Création du use case en utilisant le mock comme datasource
        CreateUeUseCase useCase=new CreateUeUseCase(mockFactory.Object);

        // Appel du use case
        var ueTestee=await useCase.ExecuteAsync(ueAvant);

        // Vérification du résultat
        Assert.That(ueTestee.Id, Is.EqualTo(ueFinale.Id));
        Assert.That(ueTestee.NumeroUe, Is.EqualTo(ueFinale.NumeroUe));
        Assert.That(ueTestee.Intitule, Is.EqualTo(ueFinale.Intitule));
    }

    [Test]
    public async Task AddUeDansParcoursUseCase()
    {
        long idUe = 1;
        long idParcours = 3;
        Ue ue = new Ue { Id = 1, NumeroUe = "Ue1", Intitule = "Programmation" };
        Parcours parcours = new Parcours{Id=3, NomParcours = "Ue 3", AnneeFormation = 1};

        // On initialise des faux repositories
        var mockUe = new Mock<IUeRepository>();
        var mockParcours = new Mock<IParcoursRepository>();
        List<Ue> ues = new List<Ue>();
        ues.Add(new Ue{Id=1});
        mockUe
            .Setup(repo=>repo.FindByConditionAsync(e=>e.Id.Equals(idUe)))
            .ReturnsAsync(ues);

        List<Parcours> parcourses = new List<Parcours>();
        parcourses.Add(parcours);

        Parcours parcoursFinal = new Parcours{Id=3, NomParcours = "Ue 3", AnneeFormation = 1};
        parcoursFinal.UesEnseignees.Add(ue);

        mockParcours
            .Setup(repo=>repo.FindByConditionAsync(p=>p.Id.Equals(idParcours)))
            .ReturnsAsync(parcourses);
        mockParcours
            .Setup(repo => repo.AddUeAsync(idParcours, idUe))
            .ReturnsAsync(parcoursFinal);

        // Création d'une fausse factory qui contient les faux repositories
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto=>facto.UeRepository()).Returns(mockUe.Object);
        mockFactory.Setup(facto=>facto.ParcoursRepository()).Returns(mockParcours.Object);

        // Création du use case en utilisant le mock comme datasource
        AddUeDansParcoursUseCase useCase=new AddUeDansParcoursUseCase(mockFactory.Object);

        // Appel du use case
        var parcoursTest=await useCase.ExecuteAsync(idParcours, idUe);
        // Vérification du résultat
        Assert.That(parcoursTest.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTest.UesEnseignees, Is.Not.Null);
        Assert.That(parcoursTest.UesEnseignees.Count, Is.EqualTo(1));
        Assert.That(parcoursTest.UesEnseignees[0].Id, Is.EqualTo(idUe));
    }
}
