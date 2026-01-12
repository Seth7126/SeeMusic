using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000481 RID: 1153
	public class ArgInfo : Object
	{
		// Token: 0x060037A9 RID: 14249 RVA: 0x001351A0 File Offset: 0x001333A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324491, RefRangeEnd = 1324493, XrefRangeStart = 1324480, XrefRangeEnd = 1324491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArgInfo(MethodBase method, ArgInfoType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgInfo.NativeMethodInfoPtr__ctor_Public_Void_MethodBase_ArgInfoType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x00135218 File Offset: 0x00133418
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324498, RefRangeEnd = 1324500, XrefRangeStart = 1324493, XrefRangeEnd = 1324498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetInOutArgs(Il2CppReferenceArray<Object> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgInfo.NativeMethodInfoPtr_GetInOutArgs_Public_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x00135288 File Offset: 0x00133488
		// Note: this type is marked as 'beforefieldinit'.
		static ArgInfo()
		{
			Il2CppClassPointerStore<ArgInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "ArgInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr);
			ArgInfo.NativeFieldInfoPtr__paramMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr, "_paramMap");
			ArgInfo.NativeFieldInfoPtr__inoutArgCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr, "_inoutArgCount");
			ArgInfo.NativeFieldInfoPtr__method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr, "_method");
			ArgInfo.NativeMethodInfoPtr__ctor_Public_Void_MethodBase_ArgInfoType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr, 100671059);
			ArgInfo.NativeMethodInfoPtr_GetInOutArgs_Public_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgInfo>.NativeClassPtr, 100671060);
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x0000215C File Offset: 0x0000035C
		public ArgInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060037AD RID: 14253 RVA: 0x0013531C File Offset: 0x0013351C
		// (set) Token: 0x060037AE RID: 14254 RVA: 0x00135350 File Offset: 0x00133550
		public unsafe Il2CppStructArray<int> _paramMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfo.NativeFieldInfoPtr__paramMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfo.NativeFieldInfoPtr__paramMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x060037AF RID: 14255 RVA: 0x00135378 File Offset: 0x00133578
		// (set) Token: 0x060037B0 RID: 14256 RVA: 0x001353A0 File Offset: 0x001335A0
		public unsafe int _inoutArgCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfo.NativeFieldInfoPtr__inoutArgCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfo.NativeFieldInfoPtr__inoutArgCount)) = value;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x060037B1 RID: 14257 RVA: 0x001353C4 File Offset: 0x001335C4
		// (set) Token: 0x060037B2 RID: 14258 RVA: 0x001353F8 File Offset: 0x001335F8
		public unsafe MethodBase _method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfo.NativeFieldInfoPtr__method);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfo.NativeFieldInfoPtr__method), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002FEE RID: 12270
		private static readonly IntPtr NativeFieldInfoPtr__paramMap;

		// Token: 0x04002FEF RID: 12271
		private static readonly IntPtr NativeFieldInfoPtr__inoutArgCount;

		// Token: 0x04002FF0 RID: 12272
		private static readonly IntPtr NativeFieldInfoPtr__method;

		// Token: 0x04002FF1 RID: 12273
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodBase_ArgInfoType_0;

		// Token: 0x04002FF2 RID: 12274
		private static readonly IntPtr NativeMethodInfoPtr_GetInOutArgs_Public_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_0;
	}
}
