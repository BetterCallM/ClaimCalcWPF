using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Calc
{
	public partial class ClaimDateTime : Window
	{
		public ClaimDateTime()
		{
			InitializeComponent();

			// заполним DatePicker текущей датой
			dateTimePicker1.SelectedDate = DateTime.Today;
			dateTimePicker2.SelectedDate = DateTime.Today;
			dateTimePicker3.SelectedDate = DateTime.Today;
			dateTimePicker4.SelectedDate = DateTime.Today;
			dateTimePicker5.SelectedDate = DateTime.Today;
		}

		// Рассчитать
		private void button1_Click(object sender, RoutedEventArgs e)
		{
			string res = null;

			ClaimCalc.Calc claim = new ClaimCalc.Calc();

			claim.ClaimDay = (DateTime)dateTimePicker5.SelectedDate;
			claim.COStart = (DateTime)dateTimePicker1.SelectedDate; ;
			claim.CODEnd = (DateTime)dateTimePicker2.SelectedDate; ;
			claim.DebtStart = (DateTime)dateTimePicker3.SelectedDate; ;
			claim.DebtEnd = (DateTime)dateTimePicker4.SelectedDate; ;

			res = claim.Res();

			SetRichText(res);
		}

		// Сбросить
		private void button3_Click(object sender, RoutedEventArgs e)
		{
			dateTimePicker1.SelectedDate = DateTime.Today;
			dateTimePicker2.SelectedDate = DateTime.Today;
			dateTimePicker3.SelectedDate = DateTime.Today;
			dateTimePicker4.SelectedDate = DateTime.Today;
			dateTimePicker5.SelectedDate = DateTime.Today;

			
			SetRichText(string.Empty);
		}

		// Копировать
		private void button2_Click(object sender, RoutedEventArgs e)
		{
			string text = GetRichText();
			if (!string.IsNullOrWhiteSpace(text))
			{
				Clipboard.SetText(text);   // копируем обычный текст в буфер [web:34].
			}
		}

		// Записать строку в RichTextBox
		private void SetRichText(string text)
		{
			richTextBox1.Document.Blocks.Clear();
			if (!string.IsNullOrEmpty(text))
				richTextBox1.Document.Blocks.Add(new Paragraph(new Run(text)));
		}

		// Прочитать строку из RichTextBox
		private string GetRichText()
		{
			TextRange tr = new TextRange(
				richTextBox1.Document.ContentStart,
				richTextBox1.Document.ContentEnd);
			return tr.Text;
		}
	}
}