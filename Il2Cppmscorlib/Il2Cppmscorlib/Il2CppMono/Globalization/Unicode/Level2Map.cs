using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000055 RID: 85
	public class Level2Map : Object
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x0000BE24 File Offset: 0x0000A024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187580, XrefRangeEnd = 1187581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Level2Map(byte source, byte replace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Level2Map>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref replace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Level2Map.NativeMethodInfoPtr__ctor_Public_Void_Byte_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000BE94 File Offset: 0x0000A094
		// Note: this type is marked as 'beforefieldinit'.
		static Level2Map()
		{
			Il2CppClassPointerStore<Level2Map>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "Level2Map");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Level2Map>.NativeClassPtr);
			Level2Map.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Level2Map>.NativeClassPtr, "Source");
			Level2Map.NativeFieldInfoPtr_Replace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Level2Map>.NativeClassPtr, "Replace");
			Level2Map.NativeMethodInfoPtr__ctor_Public_Void_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Level2Map>.NativeClassPtr, 100663504);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000215C File Offset: 0x0000035C
		public Level2Map(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000BF00 File Offset: 0x0000A100
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000BF28 File Offset: 0x0000A128
		public unsafe byte Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Level2Map.NativeFieldInfoPtr_Source);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Level2Map.NativeFieldInfoPtr_Source)) = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000BF4C File Offset: 0x0000A14C
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0000BF74 File Offset: 0x0000A174
		public unsafe byte Replace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Level2Map.NativeFieldInfoPtr_Replace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Level2Map.NativeFieldInfoPtr_Replace)) = value;
			}
		}

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr_Replace;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Byte_Byte_0;
	}
}
