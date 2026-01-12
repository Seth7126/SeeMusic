using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002B RID: 43
	[StructLayout(2)]
	public struct XmlTagAttribute
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x00012890 File Offset: 0x00010A90
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTagAttribute()
		{
			Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "XmlTagAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr);
			XmlTagAttribute.NativeFieldInfoPtr_nameHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr, "nameHashCode");
			XmlTagAttribute.NativeFieldInfoPtr_valueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr, "valueType");
			XmlTagAttribute.NativeFieldInfoPtr_valueStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr, "valueStartIndex");
			XmlTagAttribute.NativeFieldInfoPtr_valueLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr, "valueLength");
			XmlTagAttribute.NativeFieldInfoPtr_valueHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr, "valueHashCode");
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00012924 File Offset: 0x00010B24
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlTagAttribute>.NativeClassPtr, ref this));
		}

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeFieldInfoPtr_nameHashCode;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeFieldInfoPtr_valueType;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeFieldInfoPtr_valueStartIndex;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_valueLength;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_valueHashCode;

		// Token: 0x040002E0 RID: 736
		[FieldOffset(0)]
		public int nameHashCode;

		// Token: 0x040002E1 RID: 737
		[FieldOffset(4)]
		public TagValueType valueType;

		// Token: 0x040002E2 RID: 738
		[FieldOffset(8)]
		public int valueStartIndex;

		// Token: 0x040002E3 RID: 739
		[FieldOffset(12)]
		public int valueLength;

		// Token: 0x040002E4 RID: 740
		[FieldOffset(16)]
		public int valueHashCode;
	}
}
