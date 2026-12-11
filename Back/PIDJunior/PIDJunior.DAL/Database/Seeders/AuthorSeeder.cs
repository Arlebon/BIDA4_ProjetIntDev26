using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class AuthorSeeder
    {

        private readonly AuthorRepository _authorRepository;

        public AuthorSeeder (AuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public void Seed()
        {
            if (_authorRepository.GetAll().Any())
                return;
            List<Author> authors = new List<Author>()
            {
                CreationAuthor("Eiichiro Oda"),
                CreationAuthor("Masashi Kishimoto"),
                CreationAuthor("Akira Toriyama"),
                CreationAuthor("Tite Kubo"),
                CreationAuthor("Hajime Isayama"),
                CreationAuthor("Yoshihiro Togashi"),
                CreationAuthor("Takehiko Inoue"),
                CreationAuthor("Naoki Urasawa"),
                CreationAuthor("Rumiko Takahashi"),
                CreationAuthor("Hiromu Arakawa"),
                CreationAuthor("Gege Akutami"),
                CreationAuthor("Koyoharu Gotouge"),
                CreationAuthor("Kohei Horikoshi"),
                CreationAuthor("Hiro Mashima"),
                CreationAuthor("Kentaro Miura"),
                CreationAuthor("Junji Ito"),
                CreationAuthor("Tsugumi Ohba"),
                CreationAuthor("Takeshi Obata"),
                CreationAuthor("Sui Ishida"),
                CreationAuthor("Yusuke Murata"),
                CreationAuthor("ONE"),
                CreationAuthor("CLAMP"),
                CreationAuthor("Makoto Yukimura"),
                CreationAuthor("Osamu Tezuka"),
                CreationAuthor("Gosho Aoyama"),
                CreationAuthor("Hirohiko Araki"),
                CreationAuthor("Paru Itagaki"),
                CreationAuthor("Shinichi Sakamoto"),
                CreationAuthor("Aka Akasaka"),
                CreationAuthor("Fujiko F. Fujio")

            };
            _authorRepository.Add(authors);
        }

        private Author CreationAuthor(string name)
        {
            return new Author()
            {
                Name = name,
            };
        }
    }
}
