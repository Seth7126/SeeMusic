using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x020003B9 RID: 953
	public class StyleSheetBuilder
	{
		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x00003789 File Offset: 0x00001989
		public StyleProperty currentProperty
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x00003789 File Offset: 0x00001989
		public StyleRule BeginRule(int ruleLine)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600318A RID: 12682 RVA: 0x00003789 File Offset: 0x00001989
		public void AddSimpleSelector(Il2CppReferenceArray<StyleSelectorPart> parts, StyleSelectorRelationship previousRelationsip)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x00003789 File Offset: 0x00001989
		public void EndComplexSelector()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x00003789 File Offset: 0x00001989
		public StyleProperty BeginProperty(string name, [Optional] int line)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x00003789 File Offset: 0x00001989
		public void AddImport(StyleSheet.ImportStruct importStruct)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(float value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(Dimension value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(StyleValueKeyword keyword)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(StyleValueFunction function)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x00003789 File Offset: 0x00001989
		public void AddCommaSeparator()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(string value, StyleValueType type)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(Color value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(Object value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003196 RID: 12694 RVA: 0x00003789 File Offset: 0x00001989
		public void AddValue(ScalableImage value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x00003789 File Offset: 0x00001989
		public void EndProperty()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x00003789 File Offset: 0x00001989
		public int EndRule()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x00003789 File Offset: 0x00001989
		public void BuildTo(StyleSheet writeTo)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x00003789 File Offset: 0x00001989
		public void RegisterVariable(string value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x00013F77 File Offset: 0x00012177
		public static void Log(string msg)
		{
		}

		// Token: 0x020003BA RID: 954
		public enum BuilderState
		{
			// Token: 0x040022B1 RID: 8881
			Init,
			// Token: 0x040022B2 RID: 8882
			Rule,
			// Token: 0x040022B3 RID: 8883
			ComplexSelector,
			// Token: 0x040022B4 RID: 8884
			Property
		}
	}
}
