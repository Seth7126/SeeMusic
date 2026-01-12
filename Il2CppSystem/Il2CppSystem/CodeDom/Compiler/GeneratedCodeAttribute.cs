using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.CodeDom.Compiler
{
	// Token: 0x020000FD RID: 253
	public sealed class GeneratedCodeAttribute : Attribute
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x00045180 File Offset: 0x00043380
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577524, XrefRangeEnd = 577527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GeneratedCodeAttribute(string tool, string version)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GeneratedCodeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tool);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(version);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratedCodeAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000451FC File Offset: 0x000433FC
		// Note: this type is marked as 'beforefieldinit'.
		static GeneratedCodeAttribute()
		{
			Il2CppClassPointerStore<GeneratedCodeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.CodeDom.Compiler", "GeneratedCodeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeneratedCodeAttribute>.NativeClassPtr);
			GeneratedCodeAttribute.NativeFieldInfoPtr_tool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedCodeAttribute>.NativeClassPtr, "tool");
			GeneratedCodeAttribute.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedCodeAttribute>.NativeClassPtr, "version");
			GeneratedCodeAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedCodeAttribute>.NativeClassPtr, 100664908);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00003353 File Offset: 0x00001553
		public GeneratedCodeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00045268 File Offset: 0x00043468
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x00045291 File Offset: 0x00043491
		public unsafe string tool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratedCodeAttribute.NativeFieldInfoPtr_tool);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratedCodeAttribute.NativeFieldInfoPtr_tool), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000452B8 File Offset: 0x000434B8
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000452E1 File Offset: 0x000434E1
		public unsafe string version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratedCodeAttribute.NativeFieldInfoPtr_version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratedCodeAttribute.NativeFieldInfoPtr_version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeFieldInfoPtr_tool;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
	}
}
