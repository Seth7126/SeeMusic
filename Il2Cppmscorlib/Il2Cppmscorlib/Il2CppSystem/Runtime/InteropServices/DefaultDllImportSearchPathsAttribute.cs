using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200053C RID: 1340
	public sealed class DefaultDllImportSearchPathsAttribute : Attribute
	{
		// Token: 0x060041A1 RID: 16801 RVA: 0x001640FC File Offset: 0x001622FC
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultDllImportSearchPathsAttribute(DllImportSearchPath paths)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultDllImportSearchPathsAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref paths;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDllImportSearchPathsAttribute.NativeMethodInfoPtr__ctor_Public_Void_DllImportSearchPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x0016415C File Offset: 0x0016235C
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultDllImportSearchPathsAttribute()
		{
			Il2CppClassPointerStore<DefaultDllImportSearchPathsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "DefaultDllImportSearchPathsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultDllImportSearchPathsAttribute>.NativeClassPtr);
			DefaultDllImportSearchPathsAttribute.NativeFieldInfoPtr__paths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultDllImportSearchPathsAttribute>.NativeClassPtr, "_paths");
			DefaultDllImportSearchPathsAttribute.NativeMethodInfoPtr__ctor_Public_Void_DllImportSearchPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDllImportSearchPathsAttribute>.NativeClassPtr, 100672043);
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DefaultDllImportSearchPathsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x001641B4 File Offset: 0x001623B4
		// (set) Token: 0x060041A5 RID: 16805 RVA: 0x001641DC File Offset: 0x001623DC
		public unsafe DllImportSearchPath _paths
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDllImportSearchPathsAttribute.NativeFieldInfoPtr__paths);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDllImportSearchPathsAttribute.NativeFieldInfoPtr__paths)) = value;
			}
		}

		// Token: 0x0400373B RID: 14139
		private static readonly IntPtr NativeFieldInfoPtr__paths;

		// Token: 0x0400373C RID: 14140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DllImportSearchPath_0;
	}
}
