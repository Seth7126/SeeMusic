using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005A2 RID: 1442
	[Serializable]
	public sealed class DefaultDependencyAttribute : Attribute
	{
		// Token: 0x06004469 RID: 17513 RVA: 0x00170A9C File Offset: 0x0016EC9C
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultDependencyAttribute(LoadHint loadHintArgument)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultDependencyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref loadHintArgument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDependencyAttribute.NativeMethodInfoPtr__ctor_Public_Void_LoadHint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x00170AFC File Offset: 0x0016ECFC
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultDependencyAttribute()
		{
			Il2CppClassPointerStore<DefaultDependencyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "DefaultDependencyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultDependencyAttribute>.NativeClassPtr);
			DefaultDependencyAttribute.NativeFieldInfoPtr_loadHint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultDependencyAttribute>.NativeClassPtr, "loadHint");
			DefaultDependencyAttribute.NativeMethodInfoPtr__ctor_Public_Void_LoadHint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDependencyAttribute>.NativeClassPtr, 100672350);
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DefaultDependencyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x0600446C RID: 17516 RVA: 0x00170B54 File Offset: 0x0016ED54
		// (set) Token: 0x0600446D RID: 17517 RVA: 0x00170B7C File Offset: 0x0016ED7C
		public unsafe LoadHint loadHint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDependencyAttribute.NativeFieldInfoPtr_loadHint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDependencyAttribute.NativeFieldInfoPtr_loadHint)) = value;
			}
		}

		// Token: 0x040038F3 RID: 14579
		private static readonly IntPtr NativeFieldInfoPtr_loadHint;

		// Token: 0x040038F4 RID: 14580
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LoadHint_0;
	}
}
