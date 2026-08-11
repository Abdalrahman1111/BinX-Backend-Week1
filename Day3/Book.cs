namespace CSharp_Day3;
  public class Book
    {
        private string title;
        private string auther;

        public string Title
        {
            get => title;

            set
            {
                // بدنا نفحص اذا العنوان فارغ 
                if(string.IsNullOrWhiteSpace (value))
                throw new ArgumentException("Title cannot be empty");
                title = value; // The new value
            }
        }
        public string Auther
        {
            get => auther;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException ("Title cannot be empty");

                auther = value;
            }
        }

        public Book (string ttitle, string aauther)
        {
            if(string.IsNullOrWhiteSpace(ttitle))
             throw new ArgumentException ("Title cannot be empty");
            if(string.IsNullOrWhiteSpace(aauther))
             throw new ArgumentException ("Auther cannot be empty");

            title = ttitle;
            auther = aauther;

        }

    }