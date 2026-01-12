using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace AssemblyLister
{
	// Token: 0x02000168 RID: 360
	public static class Lister : Object
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x000473EC File Offset: 0x000455EC
		public unsafe static IEnumerable<Assembly> AllAssemblies
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1029499, RefRangeEnd = 1029500, XrefRangeStart = 1029476, XrefRangeEnd = 1029499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lister.NativeMethodInfoPtr_get_AllAssemblies_Public_Static_get_IEnumerable_1_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Assembly>>(intPtr3) : null;
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00047434 File Offset: 0x00045634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1029530, RefRangeEnd = 1029532, XrefRangeStart = 1029500, XrefRangeEnd = 1029530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Assembly> DeepWalkReferences(this Assembly assembly, HashSet<string> seen = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(seen);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lister.NativeMethodInfoPtr_DeepWalkReferences_Private_Static_IEnumerable_1_Assembly_Assembly_HashSet_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Assembly>>(intPtr3) : null;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000474AC File Offset: 0x000456AC
		// Note: this type is marked as 'beforefieldinit'.
		static Lister()
		{
			Il2CppClassPointerStore<Lister>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "AssemblyLister", "Lister");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lister>.NativeClassPtr);
			Lister.NativeMethodInfoPtr_get_AllAssemblies_Public_Static_get_IEnumerable_1_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lister>.NativeClassPtr, 100664940);
			Lister.NativeMethodInfoPtr_DeepWalkReferences_Private_Static_IEnumerable_1_Assembly_Assembly_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lister>.NativeClassPtr, 100664941);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00002409 File Offset: 0x00000609
		public Lister(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeMethodInfoPtr_get_AllAssemblies_Public_Static_get_IEnumerable_1_Assembly_0;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeMethodInfoPtr_DeepWalkReferences_Private_Static_IEnumerable_1_Assembly_Assembly_HashSet_1_String_0;

		// Token: 0x02000169 RID: 361
		[ObfuscatedName("AssemblyLister.Lister/<>c__DisplayClass1_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedHa1StseUnique : Object
		{
			// Token: 0x06000D8A RID: 3466 RVA: 0x00047504 File Offset: 0x00045704
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedHa1StseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D8B RID: 3467 RVA: 0x00047550 File Offset: 0x00045750
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029475, XrefRangeEnd = 1029476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<Assembly> _get_AllAssemblies_b__0(Assembly asm)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asm);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeMethodInfoPtr__get_AllAssemblies_b__0_Internal_IEnumerable_1_Assembly_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Assembly>>(intPtr3) : null;
				}
			}

			// Token: 0x06000D8C RID: 3468 RVA: 0x000475C0 File Offset: 0x000457C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedHa1StseUnique()
			{
				Il2CppClassPointerStore<Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Lister>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique>.NativeClassPtr);
				Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeFieldInfoPtr_seen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique>.NativeClassPtr, "seen");
				Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique>.NativeClassPtr, 100664942);
				Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeMethodInfoPtr__get_AllAssemblies_b__0_Internal_IEnumerable_1_Assembly_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique>.NativeClassPtr, 100664943);
			}

			// Token: 0x06000D8D RID: 3469 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedHa1StseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700038C RID: 908
			// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00047628 File Offset: 0x00045828
			// (set) Token: 0x06000D8F RID: 3471 RVA: 0x0004765C File Offset: 0x0004585C
			public unsafe HashSet<string> seen
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeFieldInfoPtr_seen);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lister.ObjectCompilerGeneratedNPrivateSealedHa1StseUnique.NativeFieldInfoPtr_seen), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000921 RID: 2337
			private static readonly IntPtr NativeFieldInfoPtr_seen;

			// Token: 0x04000922 RID: 2338
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000923 RID: 2339
			private static readonly IntPtr NativeMethodInfoPtr__get_AllAssemblies_b__0_Internal_IEnumerable_1_Assembly_Assembly_0;
		}
	}
}
