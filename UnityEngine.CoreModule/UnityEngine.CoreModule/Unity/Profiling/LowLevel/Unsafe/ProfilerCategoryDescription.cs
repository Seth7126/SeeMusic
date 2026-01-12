using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000023 RID: 35
	[StructLayout(2)]
	public struct ProfilerCategoryDescription
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00003F20 File Offset: 0x00002120
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerCategoryDescription()
		{
			Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling.LowLevel.Unsafe", "ProfilerCategoryDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr);
			ProfilerCategoryDescription.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, "Id");
			ProfilerCategoryDescription.NativeFieldInfoPtr_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, "Flags");
			ProfilerCategoryDescription.NativeFieldInfoPtr_Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, "Color");
			ProfilerCategoryDescription.NativeFieldInfoPtr_reserved0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, "reserved0");
			ProfilerCategoryDescription.NativeFieldInfoPtr_NameUtf8Len = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, "NameUtf8Len");
			ProfilerCategoryDescription.NativeFieldInfoPtr_NameUtf8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, "NameUtf8");
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00003FC8 File Offset: 0x000021C8
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProfilerCategoryDescription>.NativeClassPtr, ref this));
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00003FDA File Offset: 0x000021DA
		public string Name
		{
			get
			{
				return ProfilerUnsafeUtility.Utf8ToString(this.NameUtf8, this.NameUtf8Len);
			}
		}

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeFieldInfoPtr_Flags;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeFieldInfoPtr_Color;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeFieldInfoPtr_reserved0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr_NameUtf8Len;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeFieldInfoPtr_NameUtf8;

		// Token: 0x04000098 RID: 152
		[FieldOffset(0)]
		public readonly ushort Id;

		// Token: 0x04000099 RID: 153
		[FieldOffset(2)]
		public readonly ushort Flags;

		// Token: 0x0400009A RID: 154
		[FieldOffset(4)]
		public readonly global::UnityEngine.Color32 Color;

		// Token: 0x0400009B RID: 155
		[FieldOffset(8)]
		public readonly int reserved0;

		// Token: 0x0400009C RID: 156
		[FieldOffset(12)]
		public readonly int NameUtf8Len;

		// Token: 0x0400009D RID: 157
		[FieldOffset(16)]
		public readonly IntPtr NameUtf8;
	}
}
