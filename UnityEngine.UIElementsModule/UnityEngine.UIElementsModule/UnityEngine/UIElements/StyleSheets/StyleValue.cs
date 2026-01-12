using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000367 RID: 871
	[StructLayout(2)]
	public struct StyleValue
	{
		// Token: 0x06002F27 RID: 12071 RVA: 0x000DCE94 File Offset: 0x000DB094
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValue()
		{
			Il2CppClassPointerStore<StyleValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StyleValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValue>.NativeClassPtr);
			StyleValue.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, "id");
			StyleValue.NativeFieldInfoPtr_keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, "keyword");
			StyleValue.NativeFieldInfoPtr_number = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, "number");
			StyleValue.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, "length");
			StyleValue.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, "color");
			StyleValue.NativeFieldInfoPtr_resource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, "resource");
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x000DCF3C File Offset: 0x000DB13C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleValue>.NativeClassPtr, ref this));
		}

		// Token: 0x04002163 RID: 8547
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04002164 RID: 8548
		private static readonly IntPtr NativeFieldInfoPtr_keyword;

		// Token: 0x04002165 RID: 8549
		private static readonly IntPtr NativeFieldInfoPtr_number;

		// Token: 0x04002166 RID: 8550
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x04002167 RID: 8551
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04002168 RID: 8552
		private static readonly IntPtr NativeFieldInfoPtr_resource;

		// Token: 0x04002169 RID: 8553
		[FieldOffset(0)]
		public StylePropertyId id;

		// Token: 0x0400216A RID: 8554
		[FieldOffset(4)]
		public StyleKeyword keyword;

		// Token: 0x0400216B RID: 8555
		[FieldOffset(8)]
		public float number;

		// Token: 0x0400216C RID: 8556
		[FieldOffset(8)]
		public Length length;

		// Token: 0x0400216D RID: 8557
		[FieldOffset(8)]
		public Color color;

		// Token: 0x0400216E RID: 8558
		[FieldOffset(8)]
		public GCHandle resource;
	}
}
