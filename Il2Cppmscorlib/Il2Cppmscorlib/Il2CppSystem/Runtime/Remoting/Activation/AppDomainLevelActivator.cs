using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Activation
{
	// Token: 0x0200046D RID: 1133
	public class AppDomainLevelActivator : Object
	{
		// Token: 0x060036EB RID: 14059 RVA: 0x00131D58 File Offset: 0x0012FF58
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppDomainLevelActivator(string activationUrl, IActivator next)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(activationUrl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(next);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomainLevelActivator.NativeMethodInfoPtr__ctor_Public_Void_String_IActivator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x00131DD4 File Offset: 0x0012FFD4
		public unsafe virtual IActivator NextActivator
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomainLevelActivator.NativeMethodInfoPtr_get_NextActivator_Public_Virtual_Final_New_get_IActivator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr3) : null;
			}
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x00131E2C File Offset: 0x0013002C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323956, XrefRangeEnd = 1324001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctorCall);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomainLevelActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_IConstructionReturnMessage_IConstructionCallMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IConstructionReturnMessage>(intPtr3) : null;
			}
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x00131E9C File Offset: 0x0013009C
		// Note: this type is marked as 'beforefieldinit'.
		static AppDomainLevelActivator()
		{
			Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Activation", "AppDomainLevelActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr);
			AppDomainLevelActivator.NativeFieldInfoPtr__activationUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr, "_activationUrl");
			AppDomainLevelActivator.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr, "_next");
			AppDomainLevelActivator.NativeMethodInfoPtr__ctor_Public_Void_String_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr, 100670979);
			AppDomainLevelActivator.NativeMethodInfoPtr_get_NextActivator_Public_Virtual_Final_New_get_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr, 100670980);
			AppDomainLevelActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_IConstructionReturnMessage_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomainLevelActivator>.NativeClassPtr, 100670981);
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x0000215C File Offset: 0x0000035C
		public AppDomainLevelActivator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060036F0 RID: 14064 RVA: 0x00131F30 File Offset: 0x00130130
		// (set) Token: 0x060036F1 RID: 14065 RVA: 0x00131F59 File Offset: 0x00130159
		public unsafe string _activationUrl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainLevelActivator.NativeFieldInfoPtr__activationUrl);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainLevelActivator.NativeFieldInfoPtr__activationUrl), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060036F2 RID: 14066 RVA: 0x00131F80 File Offset: 0x00130180
		// (set) Token: 0x060036F3 RID: 14067 RVA: 0x00131FB4 File Offset: 0x001301B4
		public unsafe IActivator _next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainLevelActivator.NativeFieldInfoPtr__next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainLevelActivator.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F78 RID: 12152
		private static readonly IntPtr NativeFieldInfoPtr__activationUrl;

		// Token: 0x04002F79 RID: 12153
		private static readonly IntPtr NativeFieldInfoPtr__next;

		// Token: 0x04002F7A RID: 12154
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_IActivator_0;

		// Token: 0x04002F7B RID: 12155
		private static readonly IntPtr NativeMethodInfoPtr_get_NextActivator_Public_Virtual_Final_New_get_IActivator_0;

		// Token: 0x04002F7C RID: 12156
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_IConstructionReturnMessage_IConstructionCallMessage_0;
	}
}
