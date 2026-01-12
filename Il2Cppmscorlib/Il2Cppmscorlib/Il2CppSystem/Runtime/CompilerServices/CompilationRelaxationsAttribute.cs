using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005A4 RID: 1444
	[Serializable]
	public class CompilationRelaxationsAttribute : Attribute
	{
		// Token: 0x0600446E RID: 17518 RVA: 0x00170BA0 File Offset: 0x0016EDA0
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompilationRelaxationsAttribute(int relaxations)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref relaxations;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompilationRelaxationsAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600446F RID: 17519 RVA: 0x00170C00 File Offset: 0x0016EE00
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompilationRelaxationsAttribute(CompilationRelaxations relaxations)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref relaxations;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompilationRelaxationsAttribute.NativeMethodInfoPtr__ctor_Public_Void_CompilationRelaxations_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06004470 RID: 17520 RVA: 0x00170C60 File Offset: 0x0016EE60
		public unsafe int CompilationRelaxations
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompilationRelaxationsAttribute.NativeMethodInfoPtr_get_CompilationRelaxations_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x00170CB0 File Offset: 0x0016EEB0
		// Note: this type is marked as 'beforefieldinit'.
		static CompilationRelaxationsAttribute()
		{
			Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "CompilationRelaxationsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr);
			CompilationRelaxationsAttribute.NativeFieldInfoPtr_m_relaxations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr, "m_relaxations");
			CompilationRelaxationsAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr, 100672351);
			CompilationRelaxationsAttribute.NativeMethodInfoPtr__ctor_Public_Void_CompilationRelaxations_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr, 100672352);
			CompilationRelaxationsAttribute.NativeMethodInfoPtr_get_CompilationRelaxations_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompilationRelaxationsAttribute>.NativeClassPtr, 100672353);
		}

		// Token: 0x06004472 RID: 17522 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public CompilationRelaxationsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06004473 RID: 17523 RVA: 0x00170D30 File Offset: 0x0016EF30
		// (set) Token: 0x06004474 RID: 17524 RVA: 0x00170D58 File Offset: 0x0016EF58
		public unsafe int m_relaxations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompilationRelaxationsAttribute.NativeFieldInfoPtr_m_relaxations);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompilationRelaxationsAttribute.NativeFieldInfoPtr_m_relaxations)) = value;
			}
		}

		// Token: 0x040038F7 RID: 14583
		private static readonly IntPtr NativeFieldInfoPtr_m_relaxations;

		// Token: 0x040038F8 RID: 14584
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040038F9 RID: 14585
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CompilationRelaxations_0;

		// Token: 0x040038FA RID: 14586
		private static readonly IntPtr NativeMethodInfoPtr_get_CompilationRelaxations_Public_get_Int32_0;
	}
}
