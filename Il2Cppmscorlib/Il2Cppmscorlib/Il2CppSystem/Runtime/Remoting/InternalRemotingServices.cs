using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Remoting.Metadata;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000429 RID: 1065
	public class InternalRemotingServices : Object
	{
		// Token: 0x060033B6 RID: 13238 RVA: 0x001224D0 File Offset: 0x001206D0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1318797, RefRangeEnd = 1318802, XrefRangeStart = 1318736, XrefRangeEnd = 1318797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SoapAttribute GetCachedSoapAttribute(Object reflectionObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reflectionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalRemotingServices.NativeMethodInfoPtr_GetCachedSoapAttribute_Public_Static_SoapAttribute_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SoapAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x00122530 File Offset: 0x00120730
		// Note: this type is marked as 'beforefieldinit'.
		static InternalRemotingServices()
		{
			Il2CppClassPointerStore<InternalRemotingServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "InternalRemotingServices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalRemotingServices>.NativeClassPtr);
			InternalRemotingServices.NativeFieldInfoPtr__soapAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalRemotingServices>.NativeClassPtr, "_soapAttributes");
			InternalRemotingServices.NativeMethodInfoPtr_GetCachedSoapAttribute_Public_Static_SoapAttribute_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalRemotingServices>.NativeClassPtr, 100670590);
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x0000215C File Offset: 0x0000035C
		public InternalRemotingServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060033B9 RID: 13241 RVA: 0x00122588 File Offset: 0x00120788
		// (set) Token: 0x060033BA RID: 13242 RVA: 0x001225B3 File Offset: 0x001207B3
		public unsafe static Hashtable _soapAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalRemotingServices.NativeFieldInfoPtr__soapAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalRemotingServices.NativeFieldInfoPtr__soapAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002D5E RID: 11614
		private static readonly IntPtr NativeFieldInfoPtr__soapAttributes;

		// Token: 0x04002D5F RID: 11615
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedSoapAttribute_Public_Static_SoapAttribute_Object_0;
	}
}
