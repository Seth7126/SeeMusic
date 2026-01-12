using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005A5 RID: 1445
	public sealed class InternalsVisibleToAttribute : Attribute
	{
		// Token: 0x06004475 RID: 17525 RVA: 0x00170D7C File Offset: 0x0016EF7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338363, XrefRangeEnd = 1338365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InternalsVisibleToAttribute(string assemblyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalsVisibleToAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06004476 RID: 17526 RVA: 0x00170DE0 File Offset: 0x0016EFE0
		public unsafe string AssemblyName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalsVisibleToAttribute.NativeMethodInfoPtr_get_AssemblyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700103C RID: 4156
		// (set) Token: 0x06004477 RID: 17527 RVA: 0x00170E2C File Offset: 0x0016F02C
		public unsafe bool AllInternalsVisible
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalsVisibleToAttribute.NativeMethodInfoPtr_set_AllInternalsVisible_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06004478 RID: 17528 RVA: 0x00170E80 File Offset: 0x0016F080
		// Note: this type is marked as 'beforefieldinit'.
		static InternalsVisibleToAttribute()
		{
			Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "InternalsVisibleToAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr);
			InternalsVisibleToAttribute.NativeFieldInfoPtr__assemblyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr, "_assemblyName");
			InternalsVisibleToAttribute.NativeFieldInfoPtr__allInternalsVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr, "_allInternalsVisible");
			InternalsVisibleToAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr, 100672354);
			InternalsVisibleToAttribute.NativeMethodInfoPtr_get_AssemblyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr, 100672355);
			InternalsVisibleToAttribute.NativeMethodInfoPtr_set_AllInternalsVisible_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalsVisibleToAttribute>.NativeClassPtr, 100672356);
		}

		// Token: 0x06004479 RID: 17529 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public InternalsVisibleToAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x0600447A RID: 17530 RVA: 0x00170F14 File Offset: 0x0016F114
		// (set) Token: 0x0600447B RID: 17531 RVA: 0x00170F3D File Offset: 0x0016F13D
		public unsafe string _assemblyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalsVisibleToAttribute.NativeFieldInfoPtr__assemblyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalsVisibleToAttribute.NativeFieldInfoPtr__assemblyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x0600447C RID: 17532 RVA: 0x00170F64 File Offset: 0x0016F164
		// (set) Token: 0x0600447D RID: 17533 RVA: 0x00170F8C File Offset: 0x0016F18C
		public unsafe bool _allInternalsVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalsVisibleToAttribute.NativeFieldInfoPtr__allInternalsVisible);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalsVisibleToAttribute.NativeFieldInfoPtr__allInternalsVisible)) = value;
			}
		}

		// Token: 0x040038FB RID: 14587
		private static readonly IntPtr NativeFieldInfoPtr__assemblyName;

		// Token: 0x040038FC RID: 14588
		private static readonly IntPtr NativeFieldInfoPtr__allInternalsVisible;

		// Token: 0x040038FD RID: 14589
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040038FE RID: 14590
		private static readonly IntPtr NativeMethodInfoPtr_get_AssemblyName_Public_get_String_0;

		// Token: 0x040038FF RID: 14591
		private static readonly IntPtr NativeMethodInfoPtr_set_AllInternalsVisible_Public_set_Void_Boolean_0;
	}
}
